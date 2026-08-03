using System.Reflection;

/// <summary>
/// The console side of the Merchant: what the Player sees on the south path, and the
/// Armor lines on the character stats display.
///
/// Console input and output are redirected, so these cannot run alongside anything
/// else that touches the console.
/// </summary>
[TestClass]
[DoNotParallelize]
public class MerchantEncounterTests
{
    private TextReader? _originalIn;
    private TextWriter? _originalOut;

    [TestInitialize]
    public void Setup()
    {
        _originalIn = Console.In;
        _originalOut = Console.Out;
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (_originalIn != null)
            Console.SetIn(_originalIn);

        if (_originalOut != null)
            Console.SetOut(_originalOut);
    }

    private static Messages CreateMessages(string language = "English")
    {
        Messages messages = new Messages();
        messages.SetCurrentLanguage(language);
        messages.ReadDictionary();
        return messages;
    }

    private static Player CreatePlayer(int gold)
    {
        return new Player
        {
            Name = "TestHero",
            Race = "Human",
            Occupation = "Fighter",
            Strength = 15,
            Agility = 12,
            HealthPoints = 25,
            Gold = gold,
            Weapon = new Weapon("long sword", 12, "-)=====>")
        };
    }

    /// <summary>
    /// Drives the private encounter handler with the given keystrokes and returns
    /// everything it printed. Mirrors how HandleDragonEncounter is tested.
    /// </summary>
    private static string RunMerchantEncounter(Player player, Merchant merchant, Messages messages, string input)
    {
        Console.SetIn(new StringReader(input));

        using StringWriter writer = new StringWriter();
        Console.SetOut(writer);

        MethodInfo? method = typeof(Game).GetMethod(
            "HandleMerchantEncounter",
            BindingFlags.NonPublic | BindingFlags.Instance);

        Assert.IsNotNull(method, "HandleMerchantEncounter method was not found.");

        method!.Invoke(new Game(), new object[] { player, merchant, messages });

        return writer.ToString();
    }

    // --- The shop ---

    [TestMethod]
    public void HandleMerchantEncounter_IntroducesTheMerchantAndListsHisGoodsWithThePlayersGold()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);

        string output = RunMerchantEncounter(player, merchant, messages, "3\n");

        StringAssert.Contains(output, messages.GetMessage("merchant_intro"));
        StringAssert.Contains(output, messages.GetMessage("merchant_wares_header"));
        StringAssert.Contains(output, string.Format(messages.GetMessage("merchant_your_gold"), 10));
        StringAssert.Contains(output, string.Format(
            messages.GetMessage("merchant_option_armor"),
            messages.GetMessage("armor_name"),
            merchant.ArmorPrice,
            merchant.ArmorProtection));
        StringAssert.Contains(output, string.Format(
            messages.GetMessage("merchant_option_enchantment"),
            messages.GetMessage("enchantment_name"),
            merchant.EnchantmentPrice,
            merchant.EnchantmentDamageBonus));
        StringAssert.Contains(output, messages.GetMessage("merchant_option_leave"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_SellsTheArmorAndReportsIt_WhenThePlayerBuys()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);

        string output = RunMerchantEncounter(player, merchant, messages, "1\n3\n");

        Assert.IsNotNull(player.Armor);
        Assert.AreEqual(10 - merchant.ArmorPrice, player.Gold);

        StringAssert.Contains(output, string.Format(
            messages.GetMessage("merchant_bought_armor"),
            merchant.ArmorPrice,
            messages.GetMessage("armor_name"),
            merchant.ArmorProtection));
    }

    [TestMethod]
    public void HandleMerchantEncounter_RefusesASecondSetOfArmor_AndLeavesTheGoldUntouched()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);
        player.Armor = new Armor("chain mail", 3, "[==||==]");

        string output = RunMerchantEncounter(player, merchant, messages, "1\n3\n");

        Assert.AreEqual(10, player.Gold);
        StringAssert.Contains(output, messages.GetMessage("merchant_already_has_armor"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_TellsAPlayerWhoCannotPay_AndLeavesThemUnarmored()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant(armorPrice: 20, armorProtection: 3);
        Player player = CreatePlayer(6);

        string output = RunMerchantEncounter(player, merchant, messages, "1\n3\n");

        Assert.IsNull(player.Armor);
        Assert.AreEqual(6, player.Gold);
        StringAssert.Contains(output, messages.GetMessage("merchant_cannot_afford"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_RePromptsOnInvalidInput_RatherThanLeavingTheShop()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);

        string output = RunMerchantEncounter(player, merchant, messages, "9\nbuy armor\n1\n3\n");

        StringAssert.Contains(output, messages.GetMessage("invalid"));
        Assert.IsNotNull(player.Armor, "The shop should still have been open after two invalid entries.");
    }

    [TestMethod]
    public void HandleMerchantEncounter_LeavesWithoutBuying_WhenThePlayerTakesTheirLeave()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);

        string output = RunMerchantEncounter(player, merchant, messages, "3\n");

        Assert.IsNull(player.Armor);
        Assert.AreEqual(10, player.Gold);
        StringAssert.Contains(output, messages.GetMessage("merchant_farewell"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_FindsTheMerchantStillThere_OnALaterTripSouth()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);

        RunMerchantEncounter(player, merchant, messages, "3\n");
        RunMerchantEncounter(player, merchant, messages, "1\n3\n");

        Assert.IsNotNull(player.Armor, "The Merchant should still sell the Armor on a second visit.");
        Assert.AreEqual(10 - merchant.ArmorPrice, player.Gold);
    }

    [TestMethod]
    public void HandleMerchantEncounter_DoesNotThrow_InEveryLanguage()
    {
        foreach (string language in new[] { "English", "Spanish", "French", "Italian" })
        {
            Messages messages = CreateMessages(language);

            // Three shoppers, between them reaching every message the shop can print.
            // A dropped placeholder throws a FormatException for one language only, so
            // each string has to actually be formatted somewhere.

            // Buys both — and so is told there is nothing left rather than being shown
            // the menu again. The largest Purse a Player can roll, which is what covers
            // both goods at the live prices.
            Player buyer = CreatePlayer(25);
            RunMerchantEncounter(buyer, new Merchant(), messages, "1\n1\n2\n");

            Assert.IsNotNull(buyer.Armor, $"The Armor was not sold in {language}.");
            Assert.IsTrue(buyer.WeaponIsEnchanted, $"The Enchantment was not sold in {language}.");

            // Already enchanted, then takes their leave.
            Player enchanted = CreatePlayer(25);
            enchanted.WeaponIsEnchanted = true;
            RunMerchantEncounter(enchanted, new Merchant(), messages, "2\n3\n");

            // Can afford nothing and carries no Weapon: both refusals, then leaves.
            Player pauper = CreatePlayer(0);
            pauper.Weapon = null;
            RunMerchantEncounter(pauper, new Merchant(), messages, "1\n2\n3\n");

            Assert.IsNull(pauper.Armor, $"An empty Purse bought Armor in {language}.");
        }
    }

    // --- The character stats display ---

    [TestMethod]
    public void DisplayStats_IncludesArmorAndProtection_WhenThePlayerIsArmored()
    {
        Messages messages = CreateMessages();
        Player player = CreatePlayer(5);
        player.Armor = new Armor("chain mail", 3, "[==||==]");

        using StringWriter writer = new StringWriter();
        Console.SetOut(writer);

        player.DisplayStats(messages);

        string output = writer.ToString();

        StringAssert.Contains(output, messages.GetMessage("stats_armor") + messages.GetMessage("armor_name"));
        StringAssert.Contains(output, messages.GetMessage("stats_protection") + "3");
    }

    [TestMethod]
    public void DisplayStats_OmitsTheArmorLines_WhenThePlayerIsUnarmored()
    {
        Messages messages = CreateMessages();
        Player player = CreatePlayer(5);

        using StringWriter writer = new StringWriter();
        Console.SetOut(writer);

        player.DisplayStats(messages);

        string output = writer.ToString();

        Assert.IsFalse(output.Contains(messages.GetMessage("stats_armor")),
            "An unarmored Player should have no Armor line in their character stats.");
    }

    // --- The Enchantment ---

    [TestMethod]
    public void HandleMerchantEncounter_SellsTheEnchantmentAndReportsIt_WhenThePlayerBuys()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(20);

        string output = RunMerchantEncounter(player, merchant, messages, "2\n3\n");

        Assert.IsTrue(player.WeaponIsEnchanted);
        Assert.AreEqual(12 + merchant.EnchantmentDamageBonus, player.Weapon!.MaxDamage);
        Assert.AreEqual(20 - merchant.EnchantmentPrice, player.Gold);

        StringAssert.Contains(output, string.Format(
            messages.GetMessage("merchant_bought_enchantment"),
            merchant.EnchantmentPrice,
            player.DisplayWeaponName(messages),
            player.Weapon!.MaxDamage));
    }

    [TestMethod]
    public void HandleMerchantEncounter_TellsAPlayerWhoCannotAffordTheEnchantment_AndStillSellsThemArmor()
    {
        // The refusal keeps the Player in the shop: a poor Purse must not end the
        // encounter, and the Armor is affordable to every Purse.
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(14);

        string output = RunMerchantEncounter(player, merchant, messages, "2\n1\n3\n");

        StringAssert.Contains(output, messages.GetMessage("merchant_cannot_afford"));
        Assert.IsFalse(player.WeaponIsEnchanted);
        Assert.AreEqual(12, player.Weapon!.MaxDamage);
        Assert.IsNotNull(player.Armor, "The Armor should still have been on offer after the refusal.");
        Assert.AreEqual(14 - merchant.ArmorPrice, player.Gold);
    }

    [TestMethod]
    public void HandleMerchantEncounter_RefusesASecondEnchantment_AndLeavesTheGoldUntouched()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();

        // The largest Purse a Player can roll. Two Enchantments cost more than it holds,
        // so the refusal below could also be read as poverty — which is exactly why the
        // already-enchanted check comes first, and why the message is asserted.
        Player player = CreatePlayer(25);

        RunMerchantEncounter(player, merchant, messages, "2\n3\n");
        int goldAfterEnchanting = player.Gold;
        int maxDamageAfterEnchanting = player.Weapon!.MaxDamage;

        string output = RunMerchantEncounter(player, merchant, messages, "2\n3\n");

        Assert.AreEqual(goldAfterEnchanting, player.Gold);
        Assert.AreEqual(maxDamageAfterEnchanting, player.Weapon!.MaxDamage);
        StringAssert.Contains(output, messages.GetMessage("merchant_already_enchanted"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_RefusesAPlayerWithNoWeapon_RatherThanThrowing()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(20);
        player.Weapon = null;

        string output = RunMerchantEncounter(player, merchant, messages, "2\n3\n");

        Assert.AreEqual(20, player.Gold);
        Assert.IsFalse(player.WeaponIsEnchanted);
        StringAssert.Contains(output, messages.GetMessage("merchant_no_weapon"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_BuysTheGoodThatWasSkipped_OnALaterTripSouth()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(25);

        RunMerchantEncounter(player, merchant, messages, "1\n3\n");
        RunMerchantEncounter(player, merchant, messages, "2\n3\n");

        Assert.IsNotNull(player.Armor);
        Assert.IsTrue(player.WeaponIsEnchanted);
        Assert.AreEqual(25 - merchant.ArmorPrice - merchant.EnchantmentPrice, player.Gold);
    }

    // --- Nothing left to sell ---

    [TestMethod]
    public void HandleMerchantEncounter_SaysHeHasNothingLeft_AndShowsNoMenu_WhenBothGoodsAreBought()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(25);

        // No third keystroke: buying the last good must close the encounter on its own
        // rather than offering a menu that can do nothing.
        RunMerchantEncounter(player, merchant, messages, "1\n2\n");

        Assert.IsNotNull(player.Armor);
        Assert.IsTrue(player.WeaponIsEnchanted);

        // No input at all: a menu the Player cannot use would block waiting for it.
        string output = RunMerchantEncounter(player, merchant, messages, "");

        StringAssert.Contains(output, messages.GetMessage("merchant_nothing_left"));
        Assert.IsFalse(output.Contains(messages.GetMessage("merchant_wares_header")),
            "A Player with nothing left to buy should not be shown the menu.");
    }

    // --- The enchanted Weapon on the two stats displays ---

    [TestMethod]
    public void DisplayStats_ShowsTheEnchantedNameAndTheNewMaxDamage_WhenTheWeaponIsEnchanted()
    {
        Messages messages = CreateMessages();
        Player player = CreatePlayer(5);
        player.Weapon = new Weapon("long sword", 17, "-)=====>");
        player.WeaponIsEnchanted = true;

        using StringWriter writer = new StringWriter();
        Console.SetOut(writer);

        player.DisplayStats(messages);

        string output = writer.ToString();

        StringAssert.Contains(output, messages.GetMessage("stats_weapon") + string.Format(
            messages.GetMessage("enchanted_weapon_format"),
            messages.TranslateWeaponForDisplay("long sword")));
        StringAssert.Contains(output, messages.GetMessage("stats_damage") + "17");
    }

    [TestMethod]
    public void DisplayStats_ShowsThePlainWeaponName_WhenTheWeaponIsNotEnchanted()
    {
        Messages messages = CreateMessages();
        Player player = CreatePlayer(5);

        using StringWriter writer = new StringWriter();
        Console.SetOut(writer);

        player.DisplayStats(messages);

        string output = writer.ToString();

        StringAssert.Contains(output, messages.GetMessage("stats_weapon") +
            messages.TranslateWeaponForDisplay("long sword"));
    }

    [TestMethod]
    public void GetCombatStatsDisplay_ShowsTheEnchantedNameAndTheNewMaxDamage()
    {
        // The second of the two display sites. Missing it makes the upgrade invisible
        // during the only fight in the game.
        Messages messages = CreateMessages();
        Player player = CreatePlayer(5);
        player.Weapon = new Weapon("long sword", 17, "-)=====>");
        player.WeaponIsEnchanted = true;

        Combat combat = new Combat(player, new Dragon(new Die()), messages);

        string output = combat.GetCombatStatsDisplay();

        StringAssert.Contains(output, messages.GetMessage("stats_weapon") + string.Format(
            messages.GetMessage("enchanted_weapon_format"),
            messages.TranslateWeaponForDisplay("long sword")));
        StringAssert.Contains(output, messages.GetMessage("stats_damage") + "17");
    }

    [TestMethod]
    public void DisplayWeaponName_BuildsTheEnchantedNameFromTheTranslatedOne_InEveryLanguage()
    {
        foreach (string language in new[] { "English", "Spanish", "French", "Italian" })
        {
            Messages messages = CreateMessages(language);
            Player player = CreatePlayer(5);
            player.WeaponIsEnchanted = true;

            string translated = messages.TranslateWeaponForDisplay("long sword");
            string displayed = player.DisplayWeaponName(messages);

            StringAssert.Contains(displayed, translated,
                $"The enchanted name in {language} should be built from the translated weapon name.");
            Assert.AreNotEqual(translated, displayed,
                $"The enchanted name in {language} should differ from the plain one.");
        }
    }

    [TestMethod]
    public void DisplayWeaponName_PlacesTheModifierAfterTheNoun_InTheRomanceLanguages()
    {
        // The whole reason the name is a format string rather than a translated
        // "Enchanted " prefix: Spanish, French, and Italian place the modifier after
        // the noun. A prefix would pass the test above, so placement is asserted here.
        // See ADR-0002.
        foreach (string language in new[] { "Spanish", "French", "Italian" })
        {
            Messages messages = CreateMessages(language);
            Player player = CreatePlayer(5);
            player.WeaponIsEnchanted = true;

            string translated = messages.TranslateWeaponForDisplay("long sword");
            string displayed = player.DisplayWeaponName(messages);

            Assert.IsTrue(displayed.StartsWith(translated),
                $"'{displayed}' puts the modifier in front of the noun, which is wrong in {language}.");
        }
    }
}
