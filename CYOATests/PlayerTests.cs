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
