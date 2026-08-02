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

        Assert.IsNull(player.Weapon);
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
}
