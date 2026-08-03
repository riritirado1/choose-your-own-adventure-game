[TestClass]
public class PlayerTests
{
    [TestMethod]
    public void NewPlayer_ShouldHaveDefaultValues()
    {
        Player player = new Player();

        Assert.AreEqual("", player.Name);
        Assert.AreEqual("", player.Race);
        Assert.AreEqual("", player.Occupation);

        Assert.AreEqual(0, player.Strength);
        Assert.AreEqual(0, player.Agility);
        Assert.AreEqual(0, player.HealthPoints);
        Assert.AreEqual(0, player.Gold);

        Assert.IsNull(player.Weapon);
        Assert.IsNull(player.Armor);
        Assert.IsFalse(player.WeaponIsEnchanted);
    }

    // --- RollDamage after the Enchantment ---

    [TestMethod]
    public void RollDamage_ReachesAboveTheOldMaximum_AfterTheWeaponIsEnchanted()
    {
        // The dice cannot be controlled from a test, so the upgrade is checked the same
        // way the Purse is: enough rolls that the new top of the range must be reached.
        const int sampleSize = 2000;
        const int unenchantedMaxDamage = 12;
        const int enchantedMaxDamage = unenchantedMaxDamage + 5;

        Player player = new Player
        {
            Weapon = new Weapon("long sword", enchantedMaxDamage, "-)=====>"),
            WeaponIsEnchanted = true
        };

        var rolls = new List<int>();

        for (int i = 0; i < sampleSize; i++)
        {
            int damage = player.RollDamage();

            Assert.IsTrue(damage >= 1 && damage <= enchantedMaxDamage,
                $"Damage roll {damage} fell outside 1-{enchantedMaxDamage}.");
            rolls.Add(damage);
        }

        Assert.IsTrue(rolls.Max() > unenchantedMaxDamage,
            "An enchanted weapon never rolled harder than an unenchanted one could.");
    }

    [TestMethod]
    public void Attack_TakesMoreOffTheDragon_WhenTheWeaponIsEnchanted()
    {
        // The upgrade end to end: bought from the real Merchant at the live prices, then
        // swung through the real attack path. The Player always hits and the Dragon
        // never dodges, so every swing lands.
        const int sampleSize = 2000;
        const int unenchantedMaxDamage = 12;

        Messages messages = new Messages();
        messages.ReadDictionary();

        Merchant merchant = new Merchant();

        Player player = new Player
        {
            Name = "TestHero",
            Race = "Human",
            Occupation = "Fighter",
            Strength = 20,
            Gold = merchant.EnchantmentPrice,
            Weapon = new Weapon("long sword", unenchantedMaxDamage, "-)=====>")
        };

        Assert.AreEqual(PurchaseOutcome.Bought, merchant.SellEnchantment(player));

        int enchantedMaxDamage = player.Weapon!.MaxDamage;

        Assert.IsTrue(enchantedMaxDamage > unenchantedMaxDamage,
            "The Merchant did not actually raise the weapon's Max Damage.");

        Dragon dragon = new Dragon(new Die()) { Agility = 0 };
        var hits = new List<int>();

        for (int i = 0; i < sampleSize; i++)
        {
            dragon.HealthPoints = 1000;

            player.Attack(dragon, messages);

            hits.Add(1000 - dragon.HealthPoints);
        }

        Assert.IsTrue(hits.All(damage => damage >= 1 && damage <= enchantedMaxDamage),
            $"A landed blow fell outside the enchanted band of 1-{enchantedMaxDamage}.");

        Assert.IsTrue(hits.Max() > unenchantedMaxDamage,
            "The enchanted weapon never took more off the Dragon than an unenchanted one could.");
    }

    // --- RollPurse ---
    //
    // The dice cannot be controlled from a test, so the Purse is checked statistically:
    // enough rolls that a d20 hits every face, and every one of them inside 6-25.

    [TestMethod]
    public void RollPurse_StaysWithinSixToTwentyFive_AndReachesBothEnds()
    {
        const int sampleSize = 2000;

        Player player = new Player();
        var rolls = new List<int>();

        for (int i = 0; i < sampleSize; i++)
        {
            int purse = player.RollPurse();

            Assert.IsTrue(purse >= 6 && purse <= 25, $"Purse roll {purse} fell outside 6-25.");
            rolls.Add(purse);
        }

        // Reaching both ends is what separates a real d20 plus the floor from a constant.
        // Missing a face across 2000 rolls has probability (19/20)^2000 — not flaky.
        Assert.AreEqual(6, rolls.Min(), "The Purse never reached its minimum of 6.");
        Assert.AreEqual(25, rolls.Max(), "The Purse never reached its maximum of 25.");
    }

    // --- TakeDamage ---
    //
    // Damage is passed in already rolled, which is what makes these deterministic:
    // the dice cannot be controlled from a test. See the note on Player.TakeDamage.

    [TestMethod]
    public void TakeDamage_ReducesHealthPointsByTheDamageAmount()
    {
        Player player = new Player { HealthPoints = 20 };

        player.TakeDamage(7);

        Assert.AreEqual(13, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_ClampsHealthPointsToZero_WhenDamageExceedsRemainingHealth()
    {
        Player player = new Player { HealthPoints = 5 };

        player.TakeDamage(12);

        Assert.AreEqual(0, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_LeavesHealthPointsUntouched_WhenDamageIsZero()
    {
        Player player = new Player { HealthPoints = 14 };

        player.TakeDamage(0);

        Assert.AreEqual(14, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_ReducesHealthPointsToExactlyZero_WhenDamageEqualsRemainingHealth()
    {
        Player player = new Player { HealthPoints = 9 };

        player.TakeDamage(9);

        Assert.AreEqual(0, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_AppliesEachBlow_WhenCalledRepeatedly()
    {
        Player player = new Player { HealthPoints = 20 };

        player.TakeDamage(6);
        player.TakeDamage(6);

        Assert.AreEqual(8, player.HealthPoints);
    }

    // --- TakeDamage: Armor ---
    //
    // Protection is subtracted from a blow that has already passed the dodge check, and
    // a landed blow always costs at least 1 Health Point. Both boundaries are checked
    // here because this is the only place they can be reached deterministically.

    [TestMethod]
    public void TakeDamage_ReducesALandedBlowByProtection_WhenArmored()
    {
        Player player = new Player
        {
            HealthPoints = 20,
            Armor = new Armor("chain mail", 3, "[||||]")
        };

        player.TakeDamage(12);

        Assert.AreEqual(11, player.HealthPoints, "12 damage against Protection 3 should cost 9 Health Points.");
    }

    [TestMethod]
    public void TakeDamage_CostsOneHealthPoint_WhenProtectionEqualsTheDamage()
    {
        Player player = new Player
        {
            HealthPoints = 20,
            Armor = new Armor("chain mail", 3, "[||||]")
        };

        player.TakeDamage(3);

        Assert.AreEqual(19, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_CostsOneHealthPoint_WhenTheDamageIsOne()
    {
        Player player = new Player
        {
            HealthPoints = 20,
            Armor = new Armor("chain mail", 3, "[||||]")
        };

        player.TakeDamage(1);

        Assert.AreEqual(19, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_StillCostsOneHealthPoint_WhenProtectionExceedsTheDragonsMaximumDamage()
    {
        // The floor is what keeps the game losable. Without it, Protection of 12 or more
        // makes the Dragon incapable of hurting an armored Player. See ADR-0002.
        Player player = new Player
        {
            HealthPoints = 20,
            Armor = new Armor("plate of the gods", 500, "[####]")
        };

        player.TakeDamage(12);

        Assert.AreEqual(19, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_LeavesHealthPointsUntouched_WhenAnArmoredPlayerTakesNoDamage()
    {
        // No blow landed, so the minimum-damage floor must not invent one.
        Player player = new Player
        {
            HealthPoints = 20,
            Armor = new Armor("chain mail", 3, "[||||]")
        };

        player.TakeDamage(0);

        Assert.AreEqual(20, player.HealthPoints);
    }

    [TestMethod]
    public void TakeDamage_ReturnsTheDamageActuallyDealt_WhenArmored()
    {
        Player player = new Player
        {
            HealthPoints = 20,
            Armor = new Armor("chain mail", 3, "[||||]")
        };

        int dealt = player.TakeDamage(10);

        Assert.AreEqual(7, dealt);
    }

    [TestMethod]
    public void TakeDamage_ReturnsTheDamageActuallyDealt_WhenUnarmored()
    {
        Player player = new Player { HealthPoints = 20 };

        int dealt = player.TakeDamage(10);

        Assert.AreEqual(10, dealt);
    }
}
