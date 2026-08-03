/// <summary>
/// What came of asking the Merchant for something. The caller turns this into a
/// message; the Merchant itself never touches the console.
/// </summary>
public enum PurchaseOutcome
{
    Bought,
    AlreadyOwned,
    CannotAfford
}

/// <summary>
/// The trader on the south path. Owns the price list, the affordability rules, and the
/// application of a purchase to a Player.
///
/// Has no stats and never fights — this is a transaction, not a combat encounter, so it
/// is deliberately not modelled on Dragon.
///
/// Prices arrive through the constructor with the live values as defaults, so tests can
/// assert against known numbers instead of hard-coding the economy.
/// </summary>
public class Merchant
{
    private const int LiveArmorPrice = 5;
    private const int LiveArmorProtection = 3;

    /// <summary>
    /// The canonical English name of the one Armor in the game, matching how Weapon.Type
    /// works. Translated for display through a single dictionary key rather than a
    /// display map — there is exactly one Armor, so a map would be one entry wide.
    /// </summary>
    public const string ArmorType = "chain mail";

    private const string ArmorAsciiArt = "[==||==]";

    public int ArmorPrice { get; }
    public int ArmorProtection { get; }

    public Merchant(int armorPrice = LiveArmorPrice, int armorProtection = LiveArmorProtection)
    {
        ArmorPrice = armorPrice;
        ArmorProtection = armorProtection;
    }

    public bool CanAffordArmor(Player player)
    {
        return player.Gold >= ArmorPrice;
    }

    /// <summary>
    /// Sells the Armor to the given Player, or refuses with a reason. A refusal leaves
    /// the Player exactly as they were, gold included.
    /// </summary>
    public PurchaseOutcome SellArmor(Player player)
    {
        if (player.Armor != null)
            return PurchaseOutcome.AlreadyOwned;

        if (!CanAffordArmor(player))
            return PurchaseOutcome.CannotAfford;

        player.Gold -= ArmorPrice;
        player.Armor = new Armor(ArmorType, ArmorProtection, ArmorAsciiArt);

        return PurchaseOutcome.Bought;
    }
}
