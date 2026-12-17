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

The project can only be open in one Unity instance at a time, so close the Editor before running these.

```bash
# Run EditMode tests (use -testPlatform PlayMode for play mode tests)
"D:/Unity/6000.3.31f1/Editor/Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml -logFile -

# Run a single test or fixture
"D:/Unity/6000.3.31f1/Editor/Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testFilter "Namespace.FixtureName.TestName" -logFile -
```

Unity Test Framework is installed, but there are no tests yet. Test code needs its own `.asmdef` that references `UnityEngine.TestRunner` and `UnityEditor.TestRunner`. To test gameplay code, that code must also be in an asmdef the test assembly can reference.
