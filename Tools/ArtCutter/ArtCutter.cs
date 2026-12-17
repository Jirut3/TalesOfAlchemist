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
    public static string Cut(string sourcePath, string outputFolder, float softStart, float softEnd, int maxSpread, ArtPiece[] pieces)
    {
        Bitmap source = new Bitmap(sourcePath);
        int w = source.Width, h = source.Height;
        byte[] rgb = ReadPixels(source);
        source.Dispose();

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
        while (queue.Count > 0)
        {
            int i = queue.Dequeue();
            if (spread[i] >= maxSpread) continue;
            int x = i % w, y = i / w;
            TryVisit(i, x - 1, y, w, h, dist, softEnd, isBackground, spread, queue);
            TryVisit(i, x + 1, y, w, h, dist, softEnd, isBackground, spread, queue);
            TryVisit(i, x, y - 1, w, h, dist, softEnd, isBackground, spread, queue);
            TryVisit(i, x, y + 1, w, h, dist, softEnd, isBackground, spread, queue);
        }

        // 3) คำนวณความทึบ และถอดสีพื้นออกจากพิกเซลที่โปร่งบางส่วน
        byte[] rgba = new byte[w * h * 4];
        float[] alpha = new float[w * h];
        for (int i = 0; i < w * h; i++)
        {
            float a = 1f;
            if (isBackground[i]) a = Clamp01((dist[i] - softStart) / (softEnd - softStart));
            alpha[i] = a;
            for (int c = 0; c < 3; c++)
            {
                float p = rgb[i * 3 + c] / 255f;
                float value = a > 0.001f ? (p - bg[c] * (1f - a)) / a : 0f;
                rgba[i * 4 + c] = (byte)(Clamp01(value) * 255f + 0.5f);
            }
            rgba[i * 4 + 3] = (byte)(a * 255f + 0.5f);
        }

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

    static void TryVisit(int from, int x, int y, int w, int h, float[] dist, float limit, bool[] visited, int[] spread, Queue<int> queue)
    {
        if (x < 0 || y < 0 || x >= w || y >= h) return;
        int i = y * w + x;
        if (visited[i] || dist[i] >= limit) return;
        visited[i] = true;
        spread[i] = spread[from] + 1;
        queue.Enqueue(i);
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

    // อ่านพิกเซลเป็น RGB เรียงจากบนลงล่าง
    static byte[] ReadPixels(Bitmap bitmap)
    {
        int w = bitmap.Width, h = bitmap.Height;
        BitmapData data = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        byte[] bgra = new byte[data.Stride * h];
        Marshal.Copy(data.Scan0, bgra, 0, bgra.Length);
        bitmap.UnlockBits(data);

        byte[] rgb = new byte[w * h * 3];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int s = y * data.Stride + x * 4, d = (y * w + x) * 3;
                rgb[d] = bgra[s + 2]; rgb[d + 1] = bgra[s + 1]; rgb[d + 2] = bgra[s];
            }
        return rgb;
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
