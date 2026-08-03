# 05 — Merchant sells the Enchantment

**What to build:** The Merchant's second good. Buy an Enchantment, watch your Weapon's name
and Max Damage change, and hit the Dragon harder for it.

The Enchantment costs 15 gold and adds 5 to the Max Damage of the Weapon the Player already
has. **The Merchant does not sell a Weapon.** He upgrades the one the Player's Occupation
gave them, leaving the weapon type unchanged. This is deliberate: a Magician's weapon is a
lightning bolt spell, and selling a spellcaster a sword is incoherent. ADR-0002 records the
alternatives that were rejected.

The bonus is a flat addition rather than a fixed value, so the Occupation spread survives —
an enchanted dagger stays weaker than an enchanted long sword, and the choice made at
character creation still means something after the shop.

**The enchanted Weapon's display name must be a format string with a placeholder, one per
language** — applied to the already-translated weapon name. A translated word for
"Enchanted" concatenated onto the front is grammatically wrong in Spanish, French, and
Italian, all of which place the adjective after the noun. This new placeholder is exactly
what ticket 01's parity test exists to protect.

This ticket also completes the shop, because the Enchantment is the first good a Player can
fail to afford — 5 gold buys Armor for anyone, but a Purse of 14 cannot reach 15. Roughly
45% of Players will hit this refusal.

Once both goods are bought, the Merchant has nothing left to sell. Say so plainly rather
than presenting a menu that does nothing.

**Blocked by:** 04.

**Status:** done

- [x] The Merchant offers the Enchantment alongside Armor, with its price and its effect
      stated
- [x] Buying it deducts the price and increases the Player's existing Weapon's Max Damage,
      leaving the weapon type unchanged
- [x] The enchanted Weapon displays under an enchanted name that reads correctly in all four
      languages, built from a format string rather than a prefix
- [x] The enchanted name and new Max Damage appear in both the character stats display and
      the combat stats display
- [x] A Player who cannot afford it is told so, stays in the shop, and is still offered
      Armor; their gold is unchanged
- [x] A Player whose Weapon is already enchanted is refused, and their gold is unchanged
- [x] A Player with no Weapon at all is refused rather than crashing — the Occupation-to-
      Weapon assignment has no default branch, so an unmatched Occupation leaves it unset,
      and the existing attack logic already guards for this
- [x] A Player who has bought both goods is told the Merchant has nothing left, with no menu
      shown
- [x] Buying Armor then the Enchantment, and the reverse order, reach the same final state
- [x] A Player can leave, return south later, and buy the good they skipped
- [x] The enchanted Weapon deals more damage to the Dragon in an actual playthrough
- [x] All new strings exist in all four languages and the parity test passes
- [x] Tests cover the purchase, every refusal path, and the fact that a refused purchase
      leaves the Player entirely unchanged including their gold

## Comments

Implemented. `Merchant` gained `EnchantmentPrice`, `EnchantmentDamageBonus`,
`CanAffordEnchantment`, `SellEnchantment`, and `HasNothingLeftToSell`; `Player` gained a
`WeaponIsEnchanted` flag and a `DisplayWeaponName(Messages)` method. The shop menu is now
1 (armor) / 2 (enchantment) / 3 (leave).

Four things worth knowing:

- **`DisplayWeaponName` is the one place the enchanted name is built,** and all three
  display sites now go through it — the character stats display, the combat stats display,
  and the attack narration in `Player.Attack`. The spec named the first two; the third was
  included because leaving it on the raw `TranslateWeaponForDisplay` call would have meant
  the Player's weapon reads as enchanted in their stats and unenchanted every time they
  swing it.
- **The Romance-language format strings avoid gender agreement rather than solving it.**
  A single format string per language cannot agree with both *espada larga* (feminine) and
  *arco largo* (masculine), so Spanish and Italian use the invariant post-nominal phrase
  `{0} con la runa` and French uses `{0} magique`, which is invariant in French. All three
  place the modifier after the noun, which was the point. The rune wording also avoids
  colliding with the Magician's weapon — Italian *incantesimo di fulmine* would have read
  as *incantesimo di fulmine con incantesimo*. A future language needs both properties.
- **`PurchaseOutcome` gained `NoWeapon` but not a second "already owned" value.** The
  caller knows which good it asked for, so `AlreadyOwned` maps to
  `merchant_already_has_armor` or `merchant_already_enchanted` at the `Game` layer.
- **`HasNothingLeftToSell` is checked at the top of the shop loop, not only on arrival,**
  so buying the last good closes the encounter itself instead of re-drawing a menu whose
  every option would be refused.

The `Merchant.SellEnchantment` check order is weapon-then-enchanted-then-affordability,
matching `SellArmor`'s ownership-before-affordability precedent from ticket 04: a Player
who cannot be sold the thing at all is told that rather than told they are poor.
