[TestClass]
public class ArmorTests
{
    [TestMethod]
    public void NewArmor_SetsPropertiesCorrectly()
    {
        Armor armor = new Armor("chain mail", 3, "[||||]");

        Assert.AreEqual("chain mail", armor.Type);
        Assert.AreEqual(3, armor.Protection);
        Assert.AreEqual("[||||]", armor.AsciiArt);
    }
}
