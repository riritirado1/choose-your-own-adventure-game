# 04 â€” Merchant sells Armor on the south path

**What to build:** The first complete path through the feature. Travel south, meet a
Merchant, buy Armor with your gold, see it on your character sheet and in the combat
display, then go north and take visibly less damage from the Dragon.

Today the south path prints a line of narrative and returns to the path prompt, having
changed nothing. Keep that narrative â€” print it first, then introduce the Merchant. Unlike
the north path, the south path does not end the adventure: after the shop the Player
returns to the path prompt and may go south again or north to the Dragon.

Armor costs 5 gold and gives Protection of 3. Every possible Purse can afford it.

**Protection is not a dodge bonus.** It is subtracted from damage that has *already* passed
the Dragon's dodge check. Agility avoids a blow entirely; Armor blunts one that landed. Do
not implement this by adding to Agility â€” ADR-0002 explains why that route is both
thematically backwards and quietly dangerous, since an armored Elf can reach an Agility that
makes them untouchable.

**A landed blow must always cost at least 1 Health Point.** This floor is load-bearing, not
a nicety. Without it, any Protection value at or above the Dragon's maximum damage of 12
makes the Dragon incapable of hurting the Player and the game unloseable. Implement it as an
explicit floor. Do not rely on Protection happening to be smaller than the Dragon's damage.

Armor must be displayed in **two** places â€” the character stats display and the combat stats
display shown when facing the Dragon. Missing the second makes the Armor invisible during
the only fight in the game.

The Merchant's price list comes in through its constructor with defaults, so tests can use
known numbers instead of hard-coding the live prices.

Menu input is numbered choices, matching the main menu. Do not add a translation map for
merchant input â€” the message loader throws if any of its sections is missing from any
language, so a new section is a startup crash waiting for the language someone forgot.

**Blocked by:** 02 (the damage-application seam), 03 (the Purse).

**Status:** ready-for-agent

- [x] Travelling south prints the existing south narrative, then introduces the Merchant
- [x] The Merchant lists his goods with prices alongside the Player's current gold
- [x] Buying Armor deducts its price and equips it
- [x] A Player who already owns Armor is refused with a message, and their gold is unchanged
- [x] The Player can leave without buying, and find the Merchant still there on a later trip
      south
- [x] Invalid menu input re-prompts rather than crashing or silently exiting the shop
- [x] Armor and its Protection appear in the character stats display
- [x] Armor and its Protection appear in the combat stats display
- [x] A landed blow against an armored Player deals its damage reduced by Protection
- [x] A landed blow always costs at least 1 Health Point, however large Protection is set
- [x] Combat narrates how much damage the Armor absorbed
- [x] An unarmored Player takes damage exactly as before â€” no regression for a Player who
      skipped the Merchant
- [x] Leaving the shop returns to the path prompt; the adventure does not end
- [x] All new strings exist in all four languages and the parity test passes
- [x] Tests cover the Merchant's affordability and purchase behaviour, and the damage
      reduction boundaries â€” maximum damage reduced by exactly Protection, damage below
      Protection still costing 1, and damage of 1 still costing 1
- [x] A statistical check over many armored attacks confirms damage always lands in the
      expected reduced band and never reaches zero

## Comments

Implemented. `Armor` and `Merchant` are new; `Player` gained a nullable `Armor` and the
Protection-plus-floor arithmetic inside `TakeDamage`, which now returns the damage it
actually applied so `Dragon.Attack` can narrate what the Armor absorbed. The Merchant menu
is options 1 (armor) and 2 (leave); ticket 05 will insert the Enchantment and renumber.

Two things worth knowing:

- `Merchant.SellArmor` checks "already armored" **before** affordability, so an armored
  Player with no gold is told they already own it rather than that they are poor. Either
  refusal is correct and neither spends gold; the order was picked because it is the more
  useful message.
- The existing `south_path_narrative` still ends "you are bored and return home, poor, and
  still bored" — and then a merchant appears and sells you armor. Ticket 04 said to keep
  that line, so it was kept, but the two now read oddly together. Worth a follow-up to
  reword the narrative.
