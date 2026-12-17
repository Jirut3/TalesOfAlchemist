# ตัดภาพแผ่นรวมใน Assets/Art/ArtStyle เป็นภาพแยกชิ้น (PNG พื้นโปร่งใส) ลงใน Assets/Art/Sprites
# วิธีใช้ (Windows PowerShell): powershell -ExecutionPolicy Bypass -File Tools\ArtCutter\cut_sheets.ps1
# Soft = (ใกล้สีพื้นแค่ไหนถึงนับเป็นพื้น, ไกลแค่ไหนถึงทึบ, ขอบนุ่มลามได้กี่พิกเซล, ลบขอบขาวลึกกี่พิกเซล, จุดโดดเล็กกว่ากี่พิกเซลให้ลบ, ใกล้แค่ไหนถึงลบเศษพื้นเทาที่ติดขอบ)
# ตำแหน่งกลางของแต่ละชิ้นเป็นสัดส่วนของภาพ (0-1) นับจากมุมซ้ายบน ใช้บอกว่ากลุ่มพิกเซลไหนเป็นชิ้นไหน
param(
    [string]$ProjectRoot = (Resolve-Path "$PSScriptRoot\..\.."),
    [string]$OutputRoot = ""
)

Add-Type -AssemblyName System.Drawing
Add-Type -Path "$PSScriptRoot\ArtCutter.cs" -ReferencedAssemblies System.Drawing

if ($OutputRoot -eq "") { $OutputRoot = Join-Path $ProjectRoot "Assets\Art\Sprites" }
$source = Join-Path $ProjectRoot "Assets\Art\ArtStyle"

function New-Piece($name, $x, $y) { New-Object ArtPiece($name, $x, $y) }

$sheets = @(
    @{ File = "Ingredients.png"; Folder = "Ingredients"; Soft = @(0.06, 0.20, 1000, 1, 8, 0.06); Pieces = @(
        (New-Piece "Ing_FireRoot" 0.19 0.28), (New-Piece "Ing_DawnFlower" 0.50 0.28), (New-Piece "Ing_MoonHerb" 0.81 0.30),
        (New-Piece "Ing_ShadowShroom" 0.19 0.72), (New-Piece "Ing_SilverSap" 0.50 0.72), (New-Piece "Ing_LotusDew" 0.81 0.73)) },
    @{ File = "Potions.png"; Folder = "Potions"; Soft = @(0.06, 0.20, 1000, 1, 8, 0.06); Pieces = @(
        (New-Piece "Potion_FrostCurseCure" 0.12 0.50), (New-Piece "Potion_WoundHealing" 0.31 0.51), (New-Piece "Potion_VoiceRestore" 0.50 0.50),
        (New-Piece "Potion_SweetDream" 0.69 0.50), (New-Piece "Potion_Failed" 0.87 0.51)) },
    @{ File = "Gemini_Generated_Image_8ca8de232375d25b.png"; Folder = "Characters"; Soft = @(0.02, 0.10, 3, 2, 80, 0.035); Pieces = @(
        (New-Piece "Lia_Frozen" 0.27 0.55), (New-Piece "Lia_Wounded" 0.74 0.55)) },
    @{ File = "Gemini_Generated_Image_ae1905e2144c54b6.png"; Folder = "Characters"; Soft = @(0.02, 0.10, 3, 2, 80, 0.035); Pieces = @(
        (New-Piece "Lia_Worried" 0.13 0.52), (New-Piece "Lia_Talking" 0.39 0.52), (New-Piece "Lia_Happy" 0.63 0.52), (New-Piece "Lia_Sad" 0.87 0.52)) },
    @{ File = "Gemini_Generated_Image_68c3fd42ff9762a4.png"; Folder = "Characters"; Soft = @(0.02, 0.10, 3, 2, 80, 0.035); Pieces = @(
        (New-Piece "Bua_Hoarse" 0.27 0.52), (New-Piece "Bua_Haunted" 0.74 0.52)) },
    @{ File = "Gemini_Generated_Image_f9399989221c435e.png"; Folder = "Characters"; Soft = @(0.02, 0.10, 3, 2, 80, 0.035); Pieces = @(
        (New-Piece "Bua_Tired" 0.14 0.52), (New-Piece "Bua_Talking" 0.39 0.52), (New-Piece "Bua_Happy" 0.63 0.52), (New-Piece "Bua_Sad" 0.87 0.52)) },
    @{ File = "Character.png"; Folder = "Characters"; Soft = @(0.02, 0.10, 3, 2, 80, 0.035); Pieces = @(
        (New-Piece "Cat_Normal" 0.13 0.52), (New-Piece "Cat_Wave" 0.38 0.52), (New-Piece "Cat_Thinking" 0.62 0.52), (New-Piece "Cat_Surprised" 0.87 0.52)) },
    @{ File = "Game Prop.png"; Folder = "Props"; Soft = @(0.06, 0.20, 1000, 1, 8, 0.06); Pieces = @(
        (New-Piece "Prop_Mortar" 0.21 0.21), (New-Piece "Prop_Rack" 0.50 0.21), (New-Piece "Prop_Book" 0.79 0.21),
        (New-Piece "Prop_Scale" 0.21 0.52), (New-Piece "Prop_Bottle" 0.50 0.52), (New-Piece "Prop_Spoon" 0.79 0.52),
        (New-Piece "Prop_Coin" 0.21 0.81), (New-Piece "Prop_Heart" 0.50 0.81), (New-Piece "Prop_Star" 0.79 0.81)) },
    @{ File = "PotionPots.png"; Folder = "Props"; Soft = @(0.06, 0.20, 1000, 1, 8, 0.06); Pieces = @(
        (New-Piece "Pot_Empty" 0.14 0.57), (New-Piece "Pot_Brewing" 0.38 0.57), (New-Piece "Pot_Success" 0.62 0.57), (New-Piece "Pot_Failed" 0.86 0.55)) },
    @{ File = "UI Menu.png"; Folder = "UI"; Soft = @(0.06, 0.20, 1000, 1, 8, 0.06); Pieces = @(
        (New-Piece "UI_Parchment" 0.34 0.32), (New-Piece "UI_Button" 0.76 0.20), (New-Piece "UI_ButtonHover" 0.76 0.32), (New-Piece "UI_ButtonPressed" 0.76 0.45),
        (New-Piece "UI_Ribbon" 0.33 0.63), (New-Piece "UI_Slot" 0.68 0.64), (New-Piece "UI_SlotSelected" 0.84 0.64),
        (New-Piece "UI_RoundButton" 0.31 0.82), (New-Piece "UI_CoinBar" 0.70 0.82), (New-Piece "UI_Close" 0.87 0.82)) }
)

foreach ($sheet in $sheets) {
    Write-Host "== $($sheet.File)"
    $result = [ArtCutter]::Cut((Join-Path $source $sheet.File), (Join-Path $OutputRoot $sheet.Folder), $sheet.Soft[0], $sheet.Soft[1], [int]$sheet.Soft[2], [int]$sheet.Soft[3], [int]$sheet.Soft[4], [float]$sheet.Soft[5], [ArtPiece[]]$sheet.Pieces)
    Write-Host $result
}
