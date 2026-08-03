/// <summary>
/// What came of asking the Merchant for something. The caller turns this into a
/// message; the Merchant itself never touches the console.
/// </summary>
public enum PurchaseOutcome
{
    Bought,

    /// <summary>
    /// A second set of Armor, or a second Enchantment. Which of the two it was is known
    /// to the caller from the method it called, so the two do not need separate values.
    /// </summary>
    AlreadyOwned,

    CannotAfford,

    /// <summary>There is no Weapon to enchant. Only ever returned by SellEnchantment.</summary>
    NoWeapon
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
    private const int LiveEnchantmentPrice = 15;
    private const int LiveEnchantmentDamageBonus = 5;

    /// <summary>
    /// The canonical English name of the one Armor in the game, matching how Weapon.Type
    /// works. Translated for display through a single dictionary key rather than a
    /// display map — there is exactly one Armor, so a map would be one entry wide.
    /// </summary>
    public const string ArmorType = "chain mail";

    private const string ArmorAsciiArt = "[==||==]";

    public int ArmorPrice { get; }
    public int ArmorProtection { get; }
    public int EnchantmentPrice { get; }

    /// <summary>
    /// What the Enchantment adds to the Weapon's Max Damage. A flat addition rather than
    /// a fixed value, so the Occupation spread survives the shop: an enchanted dagger
    /// stays weaker than an enchanted long sword.
    /// </summary>
    public int EnchantmentDamageBonus { get; }

    public Merchant(
        int armorPrice = LiveArmorPrice,
        int armorProtection = LiveArmorProtection,
        int enchantmentPrice = LiveEnchantmentPrice,
        int enchantmentDamageBonus = LiveEnchantmentDamageBonus)
    {
        ArmorPrice = armorPrice;
        ArmorProtection = armorProtection;
        EnchantmentPrice = enchantmentPrice;
        EnchantmentDamageBonus = enchantmentDamageBonus;
    }

    public bool CanAffordArmor(Player player)
    {
        return player.Gold >= ArmorPrice;
    }

    public bool CanAffordEnchantment(Player player)
    {
        return player.Gold >= EnchantmentPrice;
    }

    /// <summary>
    /// Whether there is nothing left this Player can be sold. The caller says so plainly
    /// rather than presenting a menu that can do nothing.
    ///
    /// A Player with no Weapon at all counts as having exhausted the Enchantment: it can
    /// never be sold to them, so leaving it on the menu offers a choice whose only
    /// possible answer is a refusal.
    /// </summary>
    public bool HasNothingLeftToSell(Player player)
    {
        bool enchantmentExhausted = player.WeaponIsEnchanted || player.Weapon == null;

        return player.Armor != null && enchantmentExhausted;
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

    /// <summary>
    /// Enchants the Weapon the Player's Occupation already gave them, or refuses with a
    /// reason. A refusal leaves the Player exactly as they were, gold included.
    ///
    /// No Weapon is sold here. The Player keeps the weapon type they chose at character
    /// creation, which is what lets a Magician's lightning bolt spell be enchanted
    /// without becoming a sword — see ADR-0002.
    ///
    /// The null-Weapon refusal is real rather than defensive: AssignWeaponByOccupation
    /// has no default branch, so an unmatched Occupation leaves the Weapon unset.
    ///
    /// The already-enchanted refusal is not redundant with the pricing either. Two
    /// Enchantments cost more than the largest possible Purse today, but that is an
    /// accident of tuning and must not be relied on as the rule.
    /// </summary>
    public PurchaseOutcome SellEnchantment(Player player)
    {
        if (player.Weapon == null)
            return PurchaseOutcome.NoWeapon;

        if (player.WeaponIsEnchanted)
            return PurchaseOutcome.AlreadyOwned;

        if (!CanAffordEnchantment(player))
            return PurchaseOutcome.CannotAfford;

        player.Gold -= EnchantmentPrice;
        player.Weapon.MaxDamage += EnchantmentDamageBonus;
        player.WeaponIsEnchanted = true;

        return PurchaseOutcome.Bought;
    }
}
