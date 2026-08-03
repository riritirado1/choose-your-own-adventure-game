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

        string output = RunMerchantEncounter(player, merchant, messages, "2\n");

        StringAssert.Contains(output, messages.GetMessage("merchant_intro"));
        StringAssert.Contains(output, messages.GetMessage("merchant_wares_header"));
        StringAssert.Contains(output, string.Format(messages.GetMessage("merchant_your_gold"), 10));
        StringAssert.Contains(output, string.Format(
            messages.GetMessage("merchant_option_armor"),
            messages.GetMessage("armor_name"),
            merchant.ArmorPrice,
            merchant.ArmorProtection));
        StringAssert.Contains(output, messages.GetMessage("merchant_option_leave"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_SellsTheArmorAndReportsIt_WhenThePlayerBuys()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);

        string output = RunMerchantEncounter(player, merchant, messages, "1\n2\n");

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

        string output = RunMerchantEncounter(player, merchant, messages, "1\n2\n");

        Assert.AreEqual(10, player.Gold);
        StringAssert.Contains(output, messages.GetMessage("merchant_already_has_armor"));
    }

    [TestMethod]
    public void HandleMerchantEncounter_TellsAPlayerWhoCannotPay_AndLeavesThemUnarmored()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant(armorPrice: 20, armorProtection: 3);
        Player player = CreatePlayer(6);

        string output = RunMerchantEncounter(player, merchant, messages, "1\n2\n");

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

        string output = RunMerchantEncounter(player, merchant, messages, "9\nbuy armor\n1\n2\n");

        StringAssert.Contains(output, messages.GetMessage("invalid"));
        Assert.IsNotNull(player.Armor, "The shop should still have been open after two invalid entries.");
    }

    [TestMethod]
    public void HandleMerchantEncounter_LeavesWithoutBuying_WhenThePlayerTakesTheirLeave()
    {
        Messages messages = CreateMessages();
        Merchant merchant = new Merchant();
        Player player = CreatePlayer(10);

        string output = RunMerchantEncounter(player, merchant, messages, "2\n");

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

        RunMerchantEncounter(player, merchant, messages, "2\n");
        RunMerchantEncounter(player, merchant, messages, "1\n2\n");

        Assert.IsNotNull(player.Armor, "The Merchant should still sell the Armor on a second visit.");
        Assert.AreEqual(10 - merchant.ArmorPrice, player.Gold);
    }

    [TestMethod]
    public void HandleMerchantEncounter_DoesNotThrow_InEveryLanguage()
    {
        foreach (string language in new[] { "English", "Spanish", "French", "Italian" })
        {
            Messages messages = CreateMessages(language);
            Player player = CreatePlayer(10);

            RunMerchantEncounter(player, new Merchant(), messages, "1\n1\n2\n");

            Assert.IsNotNull(player.Armor, $"The Armor was not sold in {language}.");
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
}
