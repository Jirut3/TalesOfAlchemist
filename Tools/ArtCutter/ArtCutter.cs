// ตัดภาพแผ่นรวม (JPEG พื้นเทา) เป็นภาพแยกชิ้น พื้นหลังโปร่งใส บันทึกเป็น PNG
// เขียนแบบ C# 5 เพื่อให้คอมไพล์ด้วย Add-Type ของ Windows PowerShell 5.1 ได้ (ดู cut_sheets.ps1)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

public class ArtPiece
{
    public string Name;
    public float CenterX; // ตำแหน่งกลางโดยประมาณ เป็นสัดส่วนของความกว้าง (0-1)
    public float CenterY; // เป็นสัดส่วนของความสูง นับจากบน (0-1)
    public ArtPiece(string name, float x, float y) { Name = name; CenterX = x; CenterY = y; }
}

public static class ArtCutter
{
    // softStart: ห่างจากสีพื้นน้อยกว่านี้ = โปร่งใสทั้งหมด
    // softEnd:   ห่างจากสีพื้นมากกว่านี้ = ทึบทั้งหมด (ระหว่างกลางจะโปร่งบางส่วน เช่น แสงเรือง)
    // maxSpread: ลามขอบนุ่มออกจากพื้นหลังได้ไกลสุดกี่พิกเซล (ตัวละครใช้ค่าน้อย ไม่ให้กินขนสีขาว)
    // haloRadius: ลบขอบสีขาว/เทาอ่อนที่ติดพื้นหลังได้ลึกสุดกี่พิกเซล (เส้นขาวรอบตัวละครจาก JPEG)
    // minIsland: จุดโดด ๆ ที่เล็กกว่านี้ (พิกเซล) ถือเป็นสัญญาณรบกวน ลบทิ้ง
    // clearLimit: พิกเซลที่ห่างจากสีพื้นน้อยกว่านี้และต่อกับพื้นหลัง = โปร่งใสทั้งหมด ลามได้ไม่จำกัด
    //             (เก็บเศษพื้นเทาที่ติดตามขอบ เช่น รอบมือที่ยกขึ้น) ต้องน้อยกว่าสีขนขาวของตัวละคร
    public static string Cut(string sourcePath, string outputFolder, float softStart, float softEnd, int maxSpread, int haloRadius, int minIsland, float clearLimit, ArtPiece[] pieces)
    {
        Bitmap source = new Bitmap(sourcePath);
        int w = source.Width, h = source.Height;
        byte[] sourceRgba = ReadPixels(source);
        source.Dispose();

        // ภาพที่ลบพื้นมาแล้ว (มุมซ้ายบนโปร่งใส): ใช้ความโปร่งใสเดิมเลย แค่แยกชิ้น
        // ภาพพื้นเทา (JPEG): ลบพื้นหลังก่อน
        float[] alpha = new float[w * h];
        byte[] rgba;
        if (sourceRgba[3] == 0)
        {
            rgba = sourceRgba;
            for (int i = 0; i < w * h; i++) alpha[i] = rgba[i * 4 + 3] / 255f;
        }
        else
        {
            rgba = RemoveBackground(sourceRgba, w, h, softStart, softEnd, maxSpread, haloRadius, clearLimit, alpha);
        }

        // ภาพที่ลบพื้นมาแล้วตั้งใจทำมา จึงลบแค่จุดเล็กมาก ๆ (ไม่ลบรายละเอียดเล็ก ๆ เช่น ประกายไฟ)
        RemoveSmallIslands(rgba, alpha, w, h, sourceRgba[3] == 0 ? Math.Min(minIsland, 6) : minIsland);
        return SplitPieces(rgba, alpha, w, h, outputFolder, pieces);
    }

    // ลบพื้นหลังสีเทา: คืนค่าพิกเซล RGBA และใส่ความทึบของแต่ละพิกเซลลงใน alpha
    static byte[] RemoveBackground(byte[] sourceRgba, int w, int h, float softStart, float softEnd, int maxSpread, int haloRadius, float clearLimit, float[] alpha)
    {
        byte[] rgb = new byte[w * h * 3];
        for (int i = 0; i < w * h; i++)
            for (int c = 0; c < 3; c++) rgb[i * 3 + c] = sourceRgba[i * 4 + c];

        float[] bg = AverageCorners(rgb, w, h);

        // ระยะห่างของแต่ละพิกเซลจากสีพื้น
        float[] dist = new float[w * h];
        for (int i = 0; i < w * h; i++)
        {
            float dr = rgb[i * 3] / 255f - bg[0];
            float dg = rgb[i * 3 + 1] / 255f - bg[1];
            float db = rgb[i * 3 + 2] / 255f - bg[2];
            dist[i] = (float)Math.Sqrt(dr * dr + dg * dg + db * db);
        }

        // 1) หาพื้นหลัง: พื้นที่สีใกล้พื้นที่แตะขอบภาพ หรือเป็นช่องว่างขนาดใหญ่ระหว่างชิ้นงาน
        int[] nearRegion = LabelRegions(dist, w, h, softStart, false);
        Dictionary<int, int> regionSize = new Dictionary<int, int>();
        HashSet<int> touchesBorder = new HashSet<int>();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int r = nearRegion[y * w + x];
                if (r == 0) continue;
                int count; regionSize.TryGetValue(r, out count); regionSize[r] = count + 1;
                if (x == 0 || y == 0 || x == w - 1 || y == h - 1) touchesBorder.Add(r);
            }
        int minHole = (w * h) / 2000;

        // 2) ลามจากพื้นหลังออกไปในพิกเซลที่ยังใกล้สีพื้น (ขอบนุ่มและแสงเรือง)
        bool[] isBackground = new bool[w * h];
        int[] spread = new int[w * h];
        Queue<int> queue = new Queue<int>();
        for (int i = 0; i < w * h; i++)
        {
            int r = nearRegion[i];
            if (r != 0 && (touchesBorder.Contains(r) || regionSize[r] >= minHole))
            {
                isBackground[i] = true;
                queue.Enqueue(i);
            }
        }
        foreach (int i in FindPockets(dist, w, h)) // ช่องพื้นเทาที่ถูกล้อมไว้ เช่น ระหว่างคันธนูกับหัว
        {
            if (isBackground[i]) continue;
            isBackground[i] = true;
            queue.Enqueue(i);
        }
        int[] haloDistance = DistanceFrom(isBackground, w, h, haloRadius);
        float bgBrightness = (bg[0] + bg[1] + bg[2]) / 3f;
        while (queue.Count > 0)
        {
            int i = queue.Dequeue();
            if (spread[i] >= maxSpread) continue;
            int x = i % w, y = i / w;
            TryVisit(i, x - 1, y, w, h, dist, softEnd, clearLimit, isBackground, spread, queue);
            TryVisit(i, x + 1, y, w, h, dist, softEnd, clearLimit, isBackground, spread, queue);
            TryVisit(i, x, y - 1, w, h, dist, softEnd, clearLimit, isBackground, spread, queue);
            TryVisit(i, x, y + 1, w, h, dist, softEnd, clearLimit, isBackground, spread, queue);
        }

        // 3) คำนวณความทึบ และถอดสีพื้นออกจากพิกเซลที่โปร่งบางส่วน
        float clearBelow = Math.Max(softStart, clearLimit);
        byte[] rgba = new byte[w * h * 4];
        for (int i = 0; i < w * h; i++)
        {
            float a = 1f;
            if (isBackground[i]) a = Clamp01((dist[i] - clearBelow) / (softEnd - clearBelow));

            // ขอบสว่างสีกลาง ๆ ที่ติดพื้นหลัง = เส้นขาวจากการบีบอัด JPEG ไม่ใช่ส่วนของภาพ
            if (haloDistance[i] > 0 && IsBrightNeutral(rgb, i, bgBrightness)) a = 0f;

            // ขอบเทาระหว่างเส้นขอบเข้มกับพื้นหลัง: ใช้สีเส้นขอบแบบโปร่งบางส่วนแทนสีเทา
            int outline = -1;
            if (a > 0f && haloDistance[i] > 0 && IsNeutral(rgb, i))
            {
                outline = DarkestNear(rgb, i, w, h, 2);
                float pixelBrightness = Brightness(rgb, i), outlineBrightness = Brightness(rgb, outline);
                if (outlineBrightness < pixelBrightness - 0.05f && pixelBrightness < bgBrightness)
                    a = Math.Min(a, Clamp01((bgBrightness - pixelBrightness) / (bgBrightness - outlineBrightness)));
                else
                    outline = -1;
            }

            alpha[i] = a;
            for (int c = 0; c < 3; c++)
            {
                float value;
                if (outline >= 0) value = rgb[outline * 3 + c] / 255f;
                else
                {
                    float p = rgb[i * 3 + c] / 255f;
                    value = a > 0.001f ? (p - bg[c] * (1f - a)) / a : 0f;
                }
                rgba[i * 4 + c] = (byte)(Clamp01(value) * 255f + 0.5f);
            }
            rgba[i * 4 + 3] = (byte)(a * 255f + 0.5f);
        }
        return rgba;
    }

    // ลบจุดโดด ๆ เล็ก ๆ (สัญญาณรบกวนบนพื้นหลัง)
    static void RemoveSmallIslands(byte[] rgba, float[] alpha, int w, int h, int minIsland)
    {
        int[] islands = LabelRegions(alpha, w, h, 0.03f, true);
        Dictionary<int, int> islandSize = new Dictionary<int, int>();
        foreach (int r in islands)
        {
            if (r == 0) continue;
            int count; islandSize.TryGetValue(r, out count); islandSize[r] = count + 1;
        }
        for (int i = 0; i < w * h; i++)
        {
            int r = islands[i];
            if (r != 0 && islandSize[r] < minIsland)
            {
                alpha[i] = 0f;
                rgba[i * 4 + 3] = 0;
            }
            else if (alpha[i] == 0f)
            {
                rgba[i * 4 + 3] = 0;
            }
        }
    }

    // แยกชิ้นงานแล้วบันทึกเป็นไฟล์ละชิ้น
    static string SplitPieces(byte[] rgba, float[] alpha, int w, int h, string outputFolder, ArtPiece[] pieces)
    {
        // 4) แยกชิ้นงาน: กลุ่มพิกเซลทึบ แล้วยกให้ชิ้นที่ตำแหน่งกลางใกล้ที่สุด
        int[] solid = LabelRegions(alpha, w, h, 0.5f, true);
        Dictionary<int, long[]> stats = new Dictionary<int, long[]>(); // sumX, sumY, count, minX, minY, maxX, maxY
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int r = solid[y * w + x];
                if (r == 0) continue;
                long[] s;
                if (!stats.TryGetValue(r, out s)) { s = new long[] { 0, 0, 0, x, y, x, y }; stats[r] = s; }
                s[0] += x; s[1] += y; s[2]++;
                s[3] = Math.Min(s[3], x); s[4] = Math.Min(s[4], y);
                s[5] = Math.Max(s[5], x); s[6] = Math.Max(s[6], y);
            }

        Dictionary<int, int> owner = new Dictionary<int, int>();
        int[][] box = new int[pieces.Length][];
        foreach (KeyValuePair<int, long[]> pair in stats)
        {
            long[] s = pair.Value;
            if (s[2] < 30) continue; // จุดเล็กมาก ข้าม
            float cx = s[0] / (float)s[2], cy = s[1] / (float)s[2];
            int best = 0; float bestDist = float.MaxValue;
            for (int p = 0; p < pieces.Length; p++)
            {
                float dx = cx - pieces[p].CenterX * w, dy = cy - pieces[p].CenterY * h;
                float d = dx * dx + dy * dy;
                if (d < bestDist) { bestDist = d; best = p; }
            }
            owner[pair.Key] = best;
            if (box[best] == null) box[best] = new int[] { (int)s[3], (int)s[4], (int)s[5], (int)s[6] };
            else
            {
                box[best][0] = Math.Min(box[best][0], (int)s[3]); box[best][1] = Math.Min(box[best][1], (int)s[4]);
                box[best][2] = Math.Max(box[best][2], (int)s[5]); box[best][3] = Math.Max(box[best][3], (int)s[6]);
            }
        }

        // 5) ครอปและบันทึกแต่ละชิ้น
        Directory.CreateDirectory(outputFolder);
        List<string> report = new List<string>();
        const int padding = 16;
        for (int p = 0; p < pieces.Length; p++)
        {
            if (box[p] == null) { report.Add(pieces[p].Name + ": NOT FOUND"); continue; }
            int x0 = Math.Max(0, box[p][0] - padding), y0 = Math.Max(0, box[p][1] - padding);
            int x1 = Math.Min(w - 1, box[p][2] + padding), y1 = Math.Min(h - 1, box[p][3] + padding);
            int cw = x1 - x0 + 1, ch = y1 - y0 + 1;

            byte[] crop = new byte[cw * ch * 4];
            for (int y = 0; y < ch; y++)
                for (int x = 0; x < cw; x++)
                {
                    int src = (y0 + y) * w + (x0 + x);
                    int dst = y * cw + x;
                    int r = solid[src];
                    int o;
                    bool otherPiece = r != 0 && owner.TryGetValue(r, out o) && o != p;
                    for (int c = 0; c < 4; c++) crop[dst * 4 + c] = otherPiece ? (byte)0 : rgba[src * 4 + c];
                }

            string path = Path.Combine(outputFolder, pieces[p].Name + ".png");
            SavePng(crop, cw, ch, path);
            report.Add(pieces[p].Name + ": " + cw + "x" + ch);
        }
        return string.Join(Environment.NewLine, report.ToArray());
    }

    // พิกเซลที่เกือบเป็นสีพื้น (< clearLimit) ไม่นับระยะลาม จึงลามผ่านเศษพื้นเทาได้ไกล
    // ส่วนพิกเซลขอบนุ่ม (< limit) ลามได้ไม่เกิน maxSpread พิกเซล
    static void TryVisit(int from, int x, int y, int w, int h, float[] dist, float limit, float clearLimit, bool[] visited, int[] spread, Queue<int> queue)
    {
        if (x < 0 || y < 0 || x >= w || y >= h) return;
        int i = y * w + x;
        if (visited[i] || dist[i] >= limit) return;
        visited[i] = true;
        spread[i] = dist[i] < clearLimit ? 0 : spread[from] + 1;
        queue.Enqueue(i);
    }

    // ช่องพื้นหลังที่ถูกตัวละครล้อมไว้ (ไม่แตะขอบภาพ): กลุ่มพิกเซลใกล้สีพื้นที่ใหญ่พอ และสีเฉลี่ยแทบเท่าสีพื้น
    // ขนสีขาวของตัวละครห่างจากสีพื้นเฉลี่ยราว 0.04 ส่วนช่องพื้นเทาราว 0.02 จึงใช้ค่าเฉลี่ยแยกกันได้
    static List<int> FindPockets(float[] dist, int w, int h)
    {
        const float regionLimit = 0.06f;
        const float maxMeanDistance = 0.022f;
        const int minSize = 150;

        int[] labels = LabelRegions(dist, w, h, regionLimit, false);
        Dictionary<int, double> sum = new Dictionary<int, double>();
        Dictionary<int, int> size = new Dictionary<int, int>();
        HashSet<int> touchesBorder = new HashSet<int>();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x, r = labels[i];
                if (r == 0) continue;
                double s; sum.TryGetValue(r, out s); sum[r] = s + dist[i];
                int c; size.TryGetValue(r, out c); size[r] = c + 1;
                if (x == 0 || y == 0 || x == w - 1 || y == h - 1) touchesBorder.Add(r);
            }

        List<int> pocket = new List<int>();
        for (int i = 0; i < w * h; i++)
        {
            int r = labels[i];
            if (r != 0 && !touchesBorder.Contains(r) && size[r] >= minSize && sum[r] / size[r] < maxMeanDistance)
                pocket.Add(i);
        }
        return pocket;
    }

    // จัดกลุ่มพิกเซลที่ติดกัน (8 ทิศ) ที่ค่า < threshold (หรือ > threshold ถ้า above = true)
    static int[] LabelRegions(float[] values, int w, int h, float threshold, bool above)
    {
        int[] labels = new int[w * h];
        int next = 1;
        Stack<int> stack = new Stack<int>();
        for (int start = 0; start < w * h; start++)
        {
            if (labels[start] != 0 || (above ? values[start] <= threshold : values[start] >= threshold)) continue;
            labels[start] = next;
            stack.Push(start);
            while (stack.Count > 0)
            {
                int i = stack.Pop();
                int x = i % w, y = i / w;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                        int n = ny * w + nx;
                        if (labels[n] != 0 || (above ? values[n] <= threshold : values[n] >= threshold)) continue;
                        labels[n] = next;
                        stack.Push(n);
                    }
            }
            next++;
        }
        return labels;
    }

    static float[] AverageCorners(byte[] rgb, int w, int h)
    {
        double[] sum = new double[3]; int count = 0;
        int[][] corners = { new[] { 0, 0 }, new[] { w - 12, 0 }, new[] { 0, h - 12 }, new[] { w - 12, h - 12 } };
        foreach (int[] corner in corners)
            for (int y = corner[1]; y < corner[1] + 12; y++)
                for (int x = corner[0]; x < corner[0] + 12; x++)
                {
                    int i = (y * w + x) * 3;
                    sum[0] += rgb[i]; sum[1] += rgb[i + 1]; sum[2] += rgb[i + 2]; count++;
                }
        return new float[] { (float)(sum[0] / count / 255), (float)(sum[1] / count / 255), (float)(sum[2] / count / 255) };
    }

    static float Clamp01(float v) { return v < 0 ? 0 : (v > 1 ? 1 : v); }

    // สว่างพอ ๆ กับหรือมากกว่าสีพื้น และเกือบไม่มีสี (ขาว/เทา)
    static bool IsBrightNeutral(byte[] rgb, int i, float bgBrightness)
    {
        return Brightness(rgb, i) >= bgBrightness - 0.03f && IsNeutral(rgb, i);
    }

    static bool IsNeutral(byte[] rgb, int i)
    {
        int max = Math.Max(rgb[i * 3], Math.Max(rgb[i * 3 + 1], rgb[i * 3 + 2]));
        int min = Math.Min(rgb[i * 3], Math.Min(rgb[i * 3 + 1], rgb[i * 3 + 2]));
        return max - min < 38; // ประมาณ 0.15
    }

    static float Brightness(byte[] rgb, int i)
    {
        return (rgb[i * 3] + rgb[i * 3 + 1] + rgb[i * 3 + 2]) / (3f * 255f);
    }

    // พิกเซลที่มืดที่สุดในรัศมี radius รอบ i (ใช้หาสีเส้นขอบ)
    static int DarkestNear(byte[] rgb, int i, int w, int h, int radius)
    {
        int x0 = i % w, y0 = i / w, best = i;
        float bestBrightness = Brightness(rgb, i);
        for (int y = Math.Max(0, y0 - radius); y <= Math.Min(h - 1, y0 + radius); y++)
            for (int x = Math.Max(0, x0 - radius); x <= Math.Min(w - 1, x0 + radius); x++)
            {
                int n = y * w + x;
                float b = Brightness(rgb, n);
                if (b < bestBrightness) { bestBrightness = b; best = n; }
            }
        return best;
    }

    // ระยะ (จำนวนก้าว 4 ทิศ) จากพื้นหลังที่ใกล้ที่สุด ไม่เกิน maxDistance
    // พื้นหลัง = 0, ไกลเกิน = -1
    static int[] DistanceFrom(bool[] source, int w, int h, int maxDistance)
    {
        int[] distance = new int[w * h];
        Queue<int> queue = new Queue<int>();
        for (int i = 0; i < w * h; i++)
        {
            distance[i] = source[i] ? 0 : -1;
            if (source[i]) queue.Enqueue(i);
        }
        int[] dx = { -1, 1, 0, 0 }, dy = { 0, 0, -1, 1 };
        while (queue.Count > 0)
        {
            int i = queue.Dequeue();
            if (distance[i] >= maxDistance) continue;
            int x = i % w, y = i / w;
            for (int k = 0; k < 4; k++)
            {
                int nx = x + dx[k], ny = y + dy[k];
                if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                int n = ny * w + nx;
                if (distance[n] != -1) continue;
                distance[n] = distance[i] + 1;
                queue.Enqueue(n);
            }
        }
        return distance;
    }

    // อ่านพิกเซลเป็น RGBA เรียงจากบนลงล่าง (ภาพ JPEG จะทึบทุกพิกเซล)
    static byte[] ReadPixels(Bitmap bitmap)
    {
        int w = bitmap.Width, h = bitmap.Height;
        BitmapData data = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        byte[] bgra = new byte[data.Stride * h];
        Marshal.Copy(data.Scan0, bgra, 0, bgra.Length);
        bitmap.UnlockBits(data);

        byte[] rgba = new byte[w * h * 4];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int s = y * data.Stride + x * 4, d = (y * w + x) * 4;
                rgba[d] = bgra[s + 2]; rgba[d + 1] = bgra[s + 1]; rgba[d + 2] = bgra[s]; rgba[d + 3] = bgra[s + 3];
            }
        return rgba;
    }

    static void SavePng(byte[] rgba, int w, int h, string path)
    {
        Bitmap bitmap = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        BitmapData data = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        byte[] bgra = new byte[data.Stride * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int s = (y * w + x) * 4, d = y * data.Stride + x * 4;
                bgra[d] = rgba[s + 2]; bgra[d + 1] = rgba[s + 1]; bgra[d + 2] = rgba[s]; bgra[d + 3] = rgba[s + 3];
            }
        Marshal.Copy(bgra, 0, data.Scan0, bgra.Length);
        bitmap.UnlockBits(data);
        bitmap.Save(path, ImageFormat.Png);
        bitmap.Dispose();
    }
}
