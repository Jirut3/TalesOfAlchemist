// ผลการรักษาลูกค้า 1 คน ใช้สรุปการตัดสินใจของผู้เล่นในหน้าฉากจบ
public class CustomerResult
{
    public CustomerData customer;
    public CustomerSituation situation;
    public RecipeData givenPotion; // null = ยาที่ไม่ตรงสูตรไหนเลย
    public bool isCorrect;
}
