/// <summary>
/// The Merchant is pure with respect to the console — it takes a Player, mutates it,
/// and returns an outcome the caller prints — so the whole transaction can be driven
/// directly from here.
///
/// Prices come through the constructor so these assertions use known numbers instead
/// of hard-coding the live ones. The defaults are checked in exactly one place, so
/// rebalancing the economy touches one test rather than all of them.
/// </summary>
[TestClass]
public class MerchantTests
{
    private const int TestArmorPrice = 4;
    private const int TestArmorProtection = 2;

    private const int SmallestPossiblePurse = 6;
    private const int LargestPossiblePurse = 25;

    private static Merchant CreateMerchant()
    {
        return new Merchant(TestArmorPrice, TestArmorProtection);
    }

    private static Player CreatePlayer(int gold)
    {
        return new Player
        {
            Name = "TestHero",
            Race = "Human",
            Occupation = "Fighter",
            HealthPoints = 20,
            Gold = gold,
            Weapon = new Weapon("long sword", 12, "-)=====>")
        };
    }

    // --- Prices ---

    [TestMethod]
    public void Merchant_UsesTheLivePrices_WhenConstructedWithoutArguments()
    {
        Merchant merchant = new Merchant();

        Assert.AreEqual(5, merchant.ArmorPrice);
        Assert.AreEqual(3, merchant.ArmorProtection);
    }

    // --- Affordability ---

    [TestMethod]
    public void CanAffordArmor_IsTrue_ForTheSmallestPossiblePurse()
    {
        // Every Purse must afford the Armor, so no roll locks a Player out of the
        // encounter. Checked against the live prices, since that is the claim.
        Merchant merchant = new Merchant();

        Assert.IsTrue(merchant.CanAffordArmor(CreatePlayer(SmallestPossiblePurse)));
    }

    [TestMethod]
    public void CanAffordArmor_IsTrue_ForTheLargestPossiblePurse()
    {
        Merchant merchant = new Merchant();

        Assert.IsTrue(merchant.CanAffordArmor(CreatePlayer(LargestPossiblePurse)));
    }

    [TestMethod]
    public void CanAffordArmor_IsTrue_WhenTheGoldExactlyCoversThePrice()
    {
        Merchant merchant = CreateMerchant();

        Assert.IsTrue(merchant.CanAffordArmor(CreatePlayer(TestArmorPrice)));
    }

    [TestMethod]
    public void CanAffordArmor_IsFalse_WhenTheGoldIsOneShort()
    {
        Merchant merchant = CreateMerchant();

        Assert.IsFalse(merchant.CanAffordArmor(CreatePlayer(TestArmorPrice - 1)));
    }

    // --- Buying ---

    [TestMethod]
    public void SellArmor_EquipsTheArmor_AndDeductsItsPrice()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(10);

        PurchaseOutcome outcome = merchant.SellArmor(player);

        Assert.AreEqual(PurchaseOutcome.Bought, outcome);
        Assert.IsNotNull(player.Armor);
        Assert.AreEqual(TestArmorProtection, player.Armor!.Protection);
        Assert.AreEqual(10 - TestArmorPrice, player.Gold);
    }

    [TestMethod]
    public void SellArmor_LeavesTheRestOfTheCharacterAlone()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(10);

        merchant.SellArmor(player);

        Assert.AreEqual(20, player.HealthPoints);
        Assert.AreEqual(12, player.Weapon!.MaxDamage);
    }

    // --- Refusals ---

    [TestMethod]
    public void SellArmor_RefusesASecondSet_AndLeavesTheGoldUntouched()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(10);

        merchant.SellArmor(player);
        int goldAfterFirstPurchase = player.Gold;
        Armor firstArmor = player.Armor!;

        PurchaseOutcome outcome = merchant.SellArmor(player);

        Assert.AreEqual(PurchaseOutcome.AlreadyOwned, outcome);
        Assert.AreEqual(goldAfterFirstPurchase, player.Gold);
        Assert.AreSame(firstArmor, player.Armor);
    }

    [TestMethod]
    public void SellArmor_RefusesAPlayerWhoCannotPay_AndLeavesThemUnarmored()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(TestArmorPrice - 1);

        PurchaseOutcome outcome = merchant.SellArmor(player);

        Assert.AreEqual(PurchaseOutcome.CannotAfford, outcome);
        Assert.IsNull(player.Armor);
        Assert.AreEqual(TestArmorPrice - 1, player.Gold);
    }

    [TestMethod]
    public void SellArmor_SpendsNoGold_WhenAnArmoredPlayerCannotPayEither()
    {
        // Both refusals apply at once. Which message the Player gets is settled by the
        // order of the checks in SellArmor; what is asserted here is the part that must
        // hold whichever fires — no gold leaves a Purse that cannot afford anything.
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(0);
        player.Armor = new Armor("chain mail", TestArmorProtection, "[||||]");

        merchant.SellArmor(player);

        Assert.AreEqual(0, player.Gold);
    }
}
