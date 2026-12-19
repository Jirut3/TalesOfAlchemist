# Tales of Alchemist
เกม 2D จำลองร้านปรุงยาเวทมนตร์ Unity 6.3 LTS, URP 2D, Single Player, PC

## ภาพรวมเกม
ลูกค้าเข้าร้าน → เล่าปัญหา → ผู้เล่นเลือกคำถามวิเคราะห์ปัญหา → เลือกวัตถุดิบ → ปรุงยา → ส่งยา ได้คะแนน → ลูกค้าคนถัดไป
ครบ 5 คนแล้วเข้าฉากจบ 2 แบบ ตามคะแนนรวม (ถึงเกณฑ์ / ไม่ถึงเกณฑ์)
ขอบเขต: ลูกค้า 5 คน, วัตถุดิบ 7 ชนิด, สูตรยา 5 สูตร, ฉากร้าน 1 ฉาก

## โครงสร้าง
- สคริปต์: Assets/Scripts/<ระบบ>/ (เช่น Dialogue, Crafting, Customer, Core)
- ข้อมูลเกม (ลูกค้า วัตถุดิบ สูตรยา) เป็น ScriptableObject เก็บใน Assets/Data/
- ฉากหลัก: Assets/Scenes/Shop.unity

## สถาปัตยกรรมโค้ด
- `Core/GameManager` เป็นจุดเริ่ม: ใส่ไว้ใน GameObject เดียวในฉาก ลาก `Assets/Data/GameConfig.asset` ใส่ช่อง Config ตอนเริ่มเกมจะสร้าง UI ทั้งหมดด้วยโค้ด และ AddComponent ระบบย่อย (`DialogueBox`, `CustomerView`, `CraftingPanel`) เอง ไม่มี UI วางไว้ในฉาก
- GameManager ดูแลคิวลูกค้า คะแนน คำถาม และฉากจบ ส่วน CraftingPanel คืนยาที่ปรุงได้ผ่าน callback (null = ไม่ตรงสูตรไหน)
- ลูกค้า 1 คนมีหลาย `CustomerSituation` เกมสุ่มมา 1 แบบทุกครั้งที่ลูกค้าเข้าร้าน
- `UI/UIBuilder` คือฟังก์ชันช่วยสร้าง UI และ `UI/UIColors` คือสีที่ใช้ร่วมกัน
- `Crafting/RecipeBook` คือหน้าต่างตำรายา เปิดทับจอจากปุ่มในหน้าเลือกวัตถุดิบ
- หน้าจอมี 3 แบบ สลับโดย GameManager: `Menu/MainMenu` (เริ่มเกม วิธีเล่น ออก) → หน้าร้าน (`gameScreen`) → `Ending/EndingScreen` (ชื่อฉากจบ บทสรุปการตัดสินใจจาก `CustomerResult` เล่นอีกครั้ง / กลับเมนู) กล่องบทพูดใช้ร่วมกันทั้งหน้าร้านและฉากจบ
- เสียง: `Audio/AudioManager` (เพลงเฟดเข้า-ออกและวนเอง, เสียงประกอบ) ไฟล์อยู่ใน `Assets/Audio/` ผูกเข้า GameConfig ด้วย Create Sample Data ทุกปุ่มที่สร้างผ่าน `UIBuilder.CreateButton` มีเสียงคลิกอัตโนมัติ (หน้าเมนูใช้ SFX_UIClick ในเกมใช้ SFX_Click) ปุ่มที่มีเสียงของตัวเองให้เรียก `UIBuilder.MuteClickSound`
- เมนูหลักมีป๊อปอัปตั้งค่า (ความดัง BGM/SFX บันทึกด้วย PlayerPrefs ใน AudioManager, รีเซ็ตฉากจบ `EndingScreen.ResetUnlocks`) และเครดิต (`GameConfig.creditText`)
- ข้อความทุกอันที่สร้างจาก `UIBuilder.CreateText` ย่อขนาดเองเมื่อยาวเกินกรอบ (Best Fit) ถ้าจะเปลี่ยนขนาดตัวอักษรภายหลังให้ใช้ `UIBuilder.SetFontSize` ไม่ใช่ `text.fontSize`
- การเปลี่ยนหน้าจอใช้ `UI/ScreenFader` (จอดำ) และ Coroutine ใน GameManager
- ฉากจบที่เคยเห็นแล้วบันทึกด้วย PlayerPrefs (`EndingScreen.Unlock`)
- ภาพทุกช่องเว้นว่างได้ ถ้าไม่มีภาพจะใช้สีแทน (`UIBuilder.SetSprite`)

## ภาพ
- `Assets/Art/ArtStyle/` เป็นภาพต้นฉบับ: แผ่นรวมหลายชิ้น (PNG ลบพื้นแล้ว) และภาพเต็มจอ (Background, HappyEnd, BadEnd, Menu เป็น JPEG)
- Unity 6.3 ในโปรเจกต์นี้นำเข้าภาพใหม่เป็น Sprite แบบ Multiple และตัดภาพเป็นชิ้นเอง (ตัวละครแสดงไม่ครบ) `Editor/ArtImportSettings.cs` บังคับให้ทุกภาพใน `Assets/Art` เป็นแบบ Single และตั้งขอบ 9-slice ให้กรอบ UI (Create Sample Data เรียกให้อัตโนมัติ) ถ้าเปลี่ยนโหมด อ้างอิงภาพในข้อมูลเดิมจะหลุด ต้องกด Create Sample Data ใหม่
- ธีม UI (ปุ่ม กรอบแผง) ตั้งใน GameConfig แล้ว `UIBuilder.SetTheme` ใช้ `CreateThemedButton` / `StylePanel` สำหรับ UI ใหม่ ส่วนกล่องบทพูดมีป้ายชื่อคนพูด (`ShowLines/ShowMessage(..., speaker)`)
- `Assets/Art/Sprites/` เป็นภาพแยกชิ้น สร้างด้วย `Tools/ArtCutter/cut_sheets.ps1` (ตำแหน่งกลางของแต่ละชิ้นกำหนดไว้ในสคริปต์) แผ่นที่โปร่งใสอยู่แล้วจะแค่แยกชิ้น ส่วนแผ่นพื้นเทาจะลบพื้นให้ก่อน ถ้าเปลี่ยนหรือเพิ่มแผ่นรวม ให้แก้รายการในสคริปต์แล้วรันใหม่ (ชื่อไฟล์เดิมจะถูกเขียนทับ อ้างอิงในข้อมูลไม่หลุด)
- ข้อมูลตัวอย่างสร้างจากเมนู Tools > Tales of Alchemist > Create Sample Data (`Editor/SampleDataCreator.cs`) ถ้าแก้เนื้อหาในโค้ดนี้แล้วกดเมนูซ้ำ จะเขียนทับไฟล์ข้อมูลเดิม

## การเขียนบทพูด
- ใช้ภาษาพูดแบบคนไทยจริง ไม่ใช้สำนวนแปล เช่น "ข้า/ท่าน" ยกเว้นตัวละครที่ตั้งใจให้พูดโบราณ
- ลูกค้าแต่ละคนมีน้ำเสียงของตัวเอง (เช่น ลีอาใช้ "ค่ะ" ป้าบัวใช้ "จ้ะ" และเรียกผู้เล่นว่า "หลาน")
- คำถามของผู้เล่นไม่ลงท้ายด้วย ครับ/ค่ะ เพราะไม่รู้เพศผู้เล่น
- คำตอบของคำถามต้องใบ้วัตถุดิบที่ถูก หรือช่วยตัดตัวหลอกได้

## กฎ
- แก้และสร้างไฟล์ใน Assets/Scripts และ Assets/Data ได้เลย
- ถามก่อนแก้ไฟล์ .unity, .prefab, ProjectSettings/, Packages/manifest.json
- ห้ามแตะ Library/, Temp/, Logs/, UserSettings/ และไฟล์ .meta
- ห้ามลบหรือเปลี่ยนชื่อ asset โดยไม่ถาม
- ใช้ภาพ placeholder ไปก่อน ยังไม่ต้องทำงานภาพจริง
- ทำทีละงานเล็ก ๆ แล้วอธิบายเป็นภาษาไทยว่าต้องกดอะไรใน Unity Editor ต่อ
- โค้ดต้องเรียบง่าย อ่านเข้าใจได้ เพราะต้องนำเสนออาจารย์

## Technical notes

- **Engine version:** Unity `6000.3.31f1`. Open the project with this exact editor version.
- **Render pipeline:** URP 2D (`Assets/Settings/UniversalRP.asset`, `Renderer2D.asset`).
- **Input:** Only the new Input System is active (`activeInputHandler: 1`). The legacy `UnityEngine.Input` API will not work. Actions are defined in `Assets/Settings/InputSystem_Actions.inputactions`.
- **UI:** uGUI (`com.unity.ugui`). UI Toolkit is also available.
- **2D packages:** 2D Animation, Aseprite and PSD importers, Tilemap (plus extras), SpriteShape.
- **Assemblies:** There are no `.asmdef` files yet, so all scripts compile into `Assembly-CSharp`.
- **Git LFS:** `.gitattributes` routes `*.png`, `*.jpg`, `*.psd`, `*.wav`, `*.mp3` and `*.ogg` through Git LFS. Add new binary formats there before committing them; `.aseprite` is not covered yet.
- **`.meta` files:** Unity creates `.meta` files automatically and uses them to keep references between assets. This is why they must not be touched.

## Commands

```bash
# Cut art sheets into transparent PNGs (Windows PowerShell; no Python on this machine)
powershell -ExecutionPolicy Bypass -File Tools/ArtCutter/cut_sheets.ps1

# Check that all scripts compile without opening Unity (Unity only recompiles when its window is focused)
U="F:/Unity/6000.3.31f1/Editor/Data"; REFS=""; for f in "$U"/Managed/UnityEngine/*.dll Library/ScriptAssemblies/UnityEngine.UI.dll Library/ScriptAssemblies/Unity.InputSystem.dll "$U"/NetStandard/ref/2.1.0/netstandard.dll; do REFS="$REFS -r:\"$f\""; done
eval "\"$U/NetCoreRuntime/dotnet.exe\" \"$U/DotNetSdkRoslyn/csc.dll\" -nologo -noconfig -nostdlib -t:library -out:/tmp/check.dll $REFS $(find Assets/Scripts -name '*.cs' | sed 's/.*/"&"/' | tr '\n' ' ')" | grep error
```

The project can only be open in one Unity instance at a time, so close the Editor before running these.

```bash
# Run EditMode tests (use -testPlatform PlayMode for play mode tests)
"F:/Unity/6000.3.31f1/Editor/Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml -logFile -

# Run a single test or fixture
"F:/Unity/6000.3.31f1/Editor/Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testFilter "Namespace.FixtureName.TestName" -logFile -
```

Unity Test Framework is installed, but there are no tests yet. Test code needs its own `.asmdef` that references `UnityEngine.TestRunner` and `UnityEditor.TestRunner`. To test gameplay code, that code must also be in an asmdef the test assembly can reference.
