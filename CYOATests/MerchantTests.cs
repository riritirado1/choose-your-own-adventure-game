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
    private const int TestEnchantmentPrice = 9;
    private const int TestEnchantmentDamageBonus = 4;

    private const int SmallestPossiblePurse = 6;
    private const int LargestPossiblePurse = 25;

    private const int StartingMaxDamage = 12;

    private static Merchant CreateMerchant()
    {
        return new Merchant(
            TestArmorPrice,
            TestArmorProtection,
            TestEnchantmentPrice,
            TestEnchantmentDamageBonus);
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
            Weapon = new Weapon("long sword", StartingMaxDamage, "-)=====>")
        };
    }

    // --- Prices ---

    [TestMethod]
    public void Merchant_UsesTheLivePrices_WhenConstructedWithoutArguments()
    {
        Merchant merchant = new Merchant();

        Assert.AreEqual(5, merchant.ArmorPrice);
        Assert.AreEqual(3, merchant.ArmorProtection);
        Assert.AreEqual(15, merchant.EnchantmentPrice);
        Assert.AreEqual(5, merchant.EnchantmentDamageBonus);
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

    // --- The Enchantment: affordability ---
    //
    // The Enchantment is the first good a Player can fail to afford. The two tests
    // against the live prices are the claim ADR-0002's purse table rests on: every
    // Purse buys Armor, and only some reach the Enchantment.

    [TestMethod]
    public void CanAffordEnchantment_IsFalse_ForTheSmallestPossiblePurse()
    {
        Merchant merchant = new Merchant();

        Assert.IsFalse(merchant.CanAffordEnchantment(CreatePlayer(SmallestPossiblePurse)));
    }

    [TestMethod]
    public void CanAffordEnchantment_IsTrue_ForTheLargestPossiblePurse()
    {
        Merchant merchant = new Merchant();

        Assert.IsTrue(merchant.CanAffordEnchantment(CreatePlayer(LargestPossiblePurse)));
    }

    [TestMethod]
    public void CanAffordEnchantment_IsTrue_WhenTheGoldExactlyCoversThePrice()
    {
        Merchant merchant = CreateMerchant();

        Assert.IsTrue(merchant.CanAffordEnchantment(CreatePlayer(TestEnchantmentPrice)));
    }

    [TestMethod]
    public void CanAffordEnchantment_IsFalse_WhenTheGoldIsOneShort()
    {
        Merchant merchant = CreateMerchant();

        Assert.IsFalse(merchant.CanAffordEnchantment(CreatePlayer(TestEnchantmentPrice - 1)));
    }

    // --- The Enchantment: buying ---

    [TestMethod]
    public void SellEnchantment_RaisesMaxDamage_AndDeductsThePrice()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);

        PurchaseOutcome outcome = merchant.SellEnchantment(player);

        Assert.AreEqual(PurchaseOutcome.Bought, outcome);
        Assert.AreEqual(StartingMaxDamage + TestEnchantmentDamageBonus, player.Weapon!.MaxDamage);
        Assert.AreEqual(20 - TestEnchantmentPrice, player.Gold);
        Assert.IsTrue(player.WeaponIsEnchanted);
    }

    [TestMethod]
    public void SellEnchantment_LeavesTheWeaponTypeUnchanged()
    {
        // The Merchant upgrades the Weapon the Occupation gave the Player rather than
        // selling one, which is what keeps a Magician's lightning bolt a spell.
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);
        player.Weapon = new Weapon("lightning bolt spell", 12, "zap~~~~~~");

        merchant.SellEnchantment(player);

        Assert.AreEqual("lightning bolt spell", player.Weapon!.Type);
        Assert.AreEqual("zap~~~~~~", player.Weapon!.AsciiArt);
    }

    [TestMethod]
    public void SellEnchantment_AddsAFlatBonus_SoTheOccupationSpreadSurvives()
    {
        // A flat addition rather than a fixed value: an enchanted dagger must still be
        // weaker than an enchanted long sword.
        Merchant merchant = CreateMerchant();

        Player thief = CreatePlayer(20);
        thief.Weapon = new Weapon("dagger", 6, "-)==>");

        Player fighter = CreatePlayer(20);

        merchant.SellEnchantment(thief);
        merchant.SellEnchantment(fighter);

        Assert.IsTrue(thief.Weapon!.MaxDamage < fighter.Weapon!.MaxDamage);
        Assert.AreEqual(6 + TestEnchantmentDamageBonus, thief.Weapon!.MaxDamage);
    }

    [TestMethod]
    public void SellEnchantment_LeavesTheRestOfTheCharacterAlone()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);

        merchant.SellEnchantment(player);

        Assert.AreEqual(20, player.HealthPoints);
        Assert.IsNull(player.Armor);
    }

    // --- The Enchantment: refusals ---

    [TestMethod]
    public void SellEnchantment_RefusesASecondEnchantment_AndLeavesTheGoldUntouched()
    {
        Merchant merchant = CreateMerchant();

        // Enough left over after the first purchase to afford a second, so the refusal
        // below is the enchanted check firing rather than an empty Purse.
        Player player = CreatePlayer(LargestPossiblePurse);

        merchant.SellEnchantment(player);
        int goldAfterFirstPurchase = player.Gold;
        int maxDamageAfterFirstPurchase = player.Weapon!.MaxDamage;

        PurchaseOutcome outcome = merchant.SellEnchantment(player);

        Assert.AreEqual(PurchaseOutcome.AlreadyOwned, outcome);
        Assert.AreEqual(goldAfterFirstPurchase, player.Gold);
        Assert.AreEqual(maxDamageAfterFirstPurchase, player.Weapon!.MaxDamage);
    }

    [TestMethod]
    public void SellEnchantment_RefusesAPlayerWithNoWeapon_RatherThanThrowing()
    {
        // AssignWeaponByOccupation has no default branch, so an unmatched Occupation
        // leaves the Weapon null. The Merchant must refuse rather than throw.
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);
        player.Weapon = null;

        PurchaseOutcome outcome = merchant.SellEnchantment(player);

        Assert.AreEqual(PurchaseOutcome.NoWeapon, outcome);
        Assert.AreEqual(20, player.Gold);
        Assert.IsFalse(player.WeaponIsEnchanted);
    }

    [TestMethod]
    public void SellEnchantment_RefusesAPlayerWhoCannotPay_AndLeavesTheWeaponUnchanged()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(TestEnchantmentPrice - 1);

        PurchaseOutcome outcome = merchant.SellEnchantment(player);

        Assert.AreEqual(PurchaseOutcome.CannotAfford, outcome);
        Assert.AreEqual(TestEnchantmentPrice - 1, player.Gold);
        Assert.AreEqual(StartingMaxDamage, player.Weapon!.MaxDamage);
        Assert.IsFalse(player.WeaponIsEnchanted);
    }

    [TestMethod]
    public void SellEnchantment_RefusesAnUnarmedPlayerWhoCouldNotPayEither_WithoutSpendingGold()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(0);
        player.Weapon = null;

        merchant.SellEnchantment(player);

        Assert.AreEqual(0, player.Gold);
    }

    // --- Sequencing ---

    [TestMethod]
    public void SellArmorAndSellEnchantment_ReachTheSameState_InEitherOrder()
    {
        Merchant merchant = CreateMerchant();

        Player armorFirst = CreatePlayer(20);
        merchant.SellArmor(armorFirst);
        merchant.SellEnchantment(armorFirst);

        Player enchantmentFirst = CreatePlayer(20);
        merchant.SellEnchantment(enchantmentFirst);
        merchant.SellArmor(enchantmentFirst);

        Assert.AreEqual(armorFirst.Gold, enchantmentFirst.Gold);
        Assert.AreEqual(armorFirst.Weapon!.MaxDamage, enchantmentFirst.Weapon!.MaxDamage);
        Assert.AreEqual(armorFirst.Armor!.Protection, enchantmentFirst.Armor!.Protection);
        Assert.AreEqual(armorFirst.WeaponIsEnchanted, enchantmentFirst.WeaponIsEnchanted);
        Assert.AreEqual(20 - TestArmorPrice - TestEnchantmentPrice, armorFirst.Gold);
    }

    // --- Nothing left to sell ---

    [TestMethod]
    public void HasNothingLeftToSell_IsFalse_ForAPlayerWhoHasBoughtNothing()
    {
        Merchant merchant = CreateMerchant();

        Assert.IsFalse(merchant.HasNothingLeftToSell(CreatePlayer(20)));
    }

    [TestMethod]
    public void HasNothingLeftToSell_IsFalse_ForAPlayerWhoHasBoughtOnlyTheArmor()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);

        merchant.SellArmor(player);

        Assert.IsFalse(merchant.HasNothingLeftToSell(player));
    }

    [TestMethod]
    public void HasNothingLeftToSell_IsFalse_ForAPlayerWhoHasBoughtOnlyTheEnchantment()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);

        merchant.SellEnchantment(player);

        Assert.IsFalse(merchant.HasNothingLeftToSell(player));
    }

    [TestMethod]
    public void HasNothingLeftToSell_IsTrue_ForAnArmoredPlayerWithNoWeaponToEnchant()
    {
        // The Enchantment can never be sold to them, so the only thing a menu could
        // offer is a refusal.
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);
        player.Weapon = null;

        merchant.SellArmor(player);

        Assert.IsTrue(merchant.HasNothingLeftToSell(player));
    }

    [TestMethod]
    public void HasNothingLeftToSell_IsFalse_ForAnUnarmoredPlayerWithNoWeapon()
    {
        // The Armor is still on offer, so the shop must stay open.
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);
        player.Weapon = null;

        Assert.IsFalse(merchant.HasNothingLeftToSell(player));
    }

    [TestMethod]
    public void HasNothingLeftToSell_IsTrue_ForAPlayerWhoHasBoughtBoth()
    {
        Merchant merchant = CreateMerchant();
        Player player = CreatePlayer(20);

        merchant.SellArmor(player);
        merchant.SellEnchantment(player);

        Assert.IsTrue(merchant.HasNothingLeftToSell(player));
    }
}
