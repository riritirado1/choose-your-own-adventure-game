using System;
using System.IO;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
[TestClass]
public class DragonTests
{

    private Messages GetMessages(string language = "English")
    {
        Messages messages = new Messages();
        messages.SetCurrentLanguage(language);
        messages.ReadDictionary();
        return messages;
    }

    [TestMethod]
    public void NewDragon_InitializesRequiredProperties()
    {
        Die die = new Die();
        Dragon dragon = new Dragon(die);

        Assert.AreEqual("Smolderfang", dragon.Name);
        Assert.IsTrue(dragon.Strength >= 1 && dragon.Strength <= 20);
        Assert.IsTrue(dragon.Agility >= 1 && dragon.Agility <= 20);
        Assert.IsTrue(dragon.HealthPoints >= 1 && dragon.HealthPoints <= 20);

        Assert.IsNotNull(dragon.Weapon);
        Assert.AreEqual("claws", dragon.Weapon.Type);
        Assert.AreEqual(12, dragon.Weapon.MaxDamage);
        Assert.IsFalse(string.IsNullOrWhiteSpace(dragon.Weapon.AsciiArt));
    }

    [TestMethod]
    public void GetRandomDefenseTaunt_ReturnsExpectedTaunt()
    {
        Die die = new Die();
        Dragon dragon = new Dragon(die);
        Messages messages = GetMessages();

        string taunt = dragon.GetRandomDefenseTaunt(messages);

        string[] validTaunts =
        {
        messages.GetMessage("dragon_defense_taunt_1"),
        messages.GetMessage("dragon_defense_taunt_2"),
        messages.GetMessage("dragon_defense_taunt_3"),
        messages.GetMessage("dragon_defense_taunt_4")
    };

        CollectionAssert.Contains(validTaunts, taunt);
    }

    [TestMethod]
    public void GetRandomDamageReply_ReturnsExpectedReply()
    {
        Die die = new Die();
        Dragon dragon = new Dragon(die);
        Messages messages = GetMessages();

        string reply = dragon.GetRandomDamageReply(messages);

        string[] validReplies =
        {
        messages.GetMessage("dragon_damage_reply_1"),
        messages.GetMessage("dragon_damage_reply_2"),
        messages.GetMessage("dragon_damage_reply_3"),
        messages.GetMessage("dragon_damage_reply_4")
    };

        CollectionAssert.Contains(validReplies, reply);
    }

    [TestMethod]
    public void Attack_ReturnsNonEmptyResultString()
    {
        Die die = new Die();
        Dragon dragon = new Dragon(die);

        Player player = new Player
        {
            Name = "TestHero",
            Agility = 10,
            HealthPoints = 30
        };

        string result = dragon.Attack(player, GetMessages());

        Assert.IsFalse(string.IsNullOrWhiteSpace(result));
    }

    [TestMethod]
    public void Attack_DoesNotIncreasePlayerHealth()
    {
        Die die = new Die();
        Dragon dragon = new Dragon(die);

        Player player = new Player
        {
            Name = "TestHero",
            Agility = 10,
            HealthPoints = 30
        };

        int startingHealth = player.HealthPoints;

        string result = dragon.Attack(player, GetMessages());

        Assert.IsTrue(player.HealthPoints <= startingHealth);
    }

    // --- Armor in combat ---
    //
    // The dice cannot be controlled from a test, so the Dragon's blows are checked
    // statistically: enough attacks that the damage roll covers its whole 1-12 range,
    // with every landed blow required to fall inside the armored band.

    /// <summary>
    /// A Player who never dodges (Agility 0) against a Dragon who never misses
    /// (Strength 20), so every attack reaches the damage step.
    /// </summary>
    private static Player CreateUndodgingPlayer(Armor? armor)
    {
        return new Player
        {
            Name = "TestHero",
            Agility = 0,
            HealthPoints = 1000,
            Armor = armor
        };
    }

    private static Dragon CreateUnmissingDragon()
    {
        return new Dragon(new Die()) { Strength = 20 };
    }

    [TestMethod]
    public void Attack_AgainstAnArmoredPlayer_AlwaysCostsBetweenOneAndTheReducedMaximum()
    {
        const int sampleSize = 2000;
        const int protection = 3;

        Dragon dragon = CreateUnmissingDragon();
        Messages messages = GetMessages();
        Player player = CreateUndodgingPlayer(new Armor("chain mail", protection, "[==||==]"));

        int expectedMaximum = dragon.Weapon.MaxDamage - protection;
        var costs = new List<int>();

        for (int i = 0; i < sampleSize; i++)
        {
            player.HealthPoints = 1000;

            dragon.Attack(player, messages);

            int cost = 1000 - player.HealthPoints;

            Assert.IsTrue(cost >= 1 && cost <= expectedMaximum,
                $"A landed blow cost {cost} Health Points, outside the armored band of 1-{expectedMaximum}.");

            costs.Add(cost);
        }

        // Both ends reached is what separates real reduction from a constant: the
        // Dragon's 1-12 roll should produce blows costing 1 and blows costing 9.
        Assert.AreEqual(1, costs.Min(), "No blow ever cost the minimum of 1 Health Point.");
        Assert.AreEqual(expectedMaximum, costs.Max(), $"No blow ever cost the reduced maximum of {expectedMaximum}.");
    }

    [TestMethod]
    public void Attack_AgainstAPlayerArmoredBeyondTheDragonsMaximumDamage_StillCostsOneHealthPoint()
    {
        // The floor holding the game losable, exercised through the real attack path.
        const int sampleSize = 200;

        Dragon dragon = CreateUnmissingDragon();
        Messages messages = GetMessages();
        Player player = CreateUndodgingPlayer(new Armor("plate of the gods", 500, "[####]"));

        for (int i = 0; i < sampleSize; i++)
        {
            player.HealthPoints = 1000;

            dragon.Attack(player, messages);

            Assert.AreEqual(999, player.HealthPoints,
                "A landed blow must always cost at least 1 Health Point, however large Protection is.");
        }
    }

    [TestMethod]
    public void Attack_AgainstAnUnarmoredPlayer_CostsTheFullDamageRange()
    {
        // No regression for a Player who skipped the Merchant: the blow lands whole.
        const int sampleSize = 2000;

        Dragon dragon = CreateUnmissingDragon();
        Messages messages = GetMessages();
        Player player = CreateUndodgingPlayer(null);

        var costs = new List<int>();

        for (int i = 0; i < sampleSize; i++)
        {
            player.HealthPoints = 1000;

            dragon.Attack(player, messages);

            costs.Add(1000 - player.HealthPoints);
        }

        Assert.AreEqual(1, costs.Min());
        Assert.AreEqual(dragon.Weapon.MaxDamage, costs.Max());
    }

    [TestMethod]
    public void Attack_NarratesWhatTheArmorAbsorbed()
    {
        const int sampleSize = 200;

        Dragon dragon = CreateUnmissingDragon();
        Messages messages = GetMessages();
        Player player = CreateUndodgingPlayer(new Armor("chain mail", 3, "[==||==]"));

        // The line is omitted when nothing was absorbed, which happens on a damage roll
        // of 1. Over 200 blows, at least one absorbs something. Matched on the text
        // before the placeholder, since the amount absorbed varies with the roll.
        string format = messages.GetMessage("armor_absorbed");
        string leadIn = format.Substring(0, format.IndexOf("{0}"));

        bool narrated = false;

        for (int i = 0; i < sampleSize && !narrated; i++)
        {
            player.HealthPoints = 1000;

            narrated = dragon.Attack(player, messages).Contains(leadIn);
        }

        Assert.IsTrue(narrated, "Combat never narrated how much damage the Armor absorbed.");
    }

    [TestMethod]
    public void Attack_KeepsPlayerHealthNonNegative()
    {
        Die die = new Die();
        Dragon dragon = new Dragon(die);

        Player player = new Player
        {
            Name = "TestHero",
            Agility = 0,
            HealthPoints = 1
        };

        string result = dragon.Attack(player, GetMessages());

        Assert.IsTrue(player.HealthPoints >= 0);
    }
}

[TestClass]
[DoNotParallelize]
public class GamePbi18Tests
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

    [TestMethod]
    public void DragonDisplayStats_UsesLocalizedLabels()
    {
        Die die = new Die();
        Dragon dragon = new Dragon(die);

        Messages messages = new Messages();
        messages.SetCurrentLanguage("English");
        messages.ReadDictionary();

        using StringWriter writer = new StringWriter();
        Console.SetOut(writer);

        dragon.DisplayStats(messages);

        string output = writer.ToString();

        StringAssert.Contains(output, messages.GetMessage("dragon_stats_header"));
        StringAssert.Contains(output, messages.GetMessage("stats_name"));
        StringAssert.Contains(output, messages.GetMessage("stats_strength"));
        StringAssert.Contains(output, messages.GetMessage("stats_agility"));
        StringAssert.Contains(output, messages.GetMessage("stats_health"));
        StringAssert.Contains(output, messages.GetMessage("stats_weapon"));
        StringAssert.Contains(output, messages.GetMessage("stats_damage"));
    }

    [TestMethod]
    public void HandleDragonEncounter_AttackPath_DisplaysEncounterFlowText()
    {
        Game game = new Game();
        Die die = new Die();
        Dragon dragon = new Dragon(die);

        Player player = new Player
        {
            Name = "TestHero",
            Race = "Human",
            Occupation = "Fighter",
            Strength = 20,
            Agility = 20,
            HealthPoints = 25,
            Weapon = new Weapon("long sword", 12, "-)=====>")
        };

        Messages messages = new Messages();
        messages.SetCurrentLanguage("English");
        messages.ReadDictionary();

        // "a" enters combat, then "r" retreats from Combat immediately
        Console.SetIn(new StringReader("a\nr\n"));

        using StringWriter writer = new StringWriter();
        Console.SetOut(writer);

        MethodInfo? method = typeof(Game).GetMethod(
            "HandleDragonEncounter",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(method, "HandleDragonEncounter method was not found.");

        method!.Invoke(game, new object[] { player, dragon, messages });

        string output = writer.ToString();

        StringAssert.Contains(output, messages.GetMessage("north_path_narrative"));
        StringAssert.Contains(output, string.Format(messages.GetMessage("dragon_intro"), dragon.Name));
        StringAssert.Contains(output, messages.GetMessage("dragon_stats_intro"));
        StringAssert.Contains(output, messages.GetMessage("dragon_encounter_prompt"));
    }

    [TestMethod]
    public void DragonEncounter_MessageKeys_AreLoaded()
    {
        Messages messages = new Messages();
        messages.SetCurrentLanguage("English");
        messages.ReadDictionary();

        Assert.AreNotEqual("[north_path_narrative]", messages.GetMessage("north_path_narrative"));
        Assert.AreNotEqual("[dragon_intro]", messages.GetMessage("dragon_intro"));
        Assert.AreNotEqual("[dragon_stats_intro]", messages.GetMessage("dragon_stats_intro"));
        Assert.AreNotEqual("[dragon_encounter_prompt]", messages.GetMessage("dragon_encounter_prompt"));
        Assert.AreNotEqual("[dragon_stats_header]", messages.GetMessage("dragon_stats_header"));
    }
}
