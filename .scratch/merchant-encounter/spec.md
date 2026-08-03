# Spec: Merchant encounter on the south path

Status: ready-for-agent
Related: ADR-0002 (Merchant encounter, Armor, and flat damage reduction)

## Problem Statement

The south path is a dead end. Choosing it prints a line of narrative and returns the
Player to the path prompt, having changed nothing. A Player can walk south ten times in a
row and be in exactly the same state as when they started.

That leaves the game with one real path. North is where the Dragon is, and it ends the
game — win, lose, or retreat. So the only decision the game asks of the Player after
character creation is "do you want to play or not," and the Race and Occupation they chose
are the only things that distinguish one run from another.

There is also nothing to do between creating a character and fighting the Dragon. The
Player is handed a Weapon by their Occupation and sent straight at a Dragon whose stats
are rolled 1–20, with no opportunity to prepare and no way to influence the odds.

## Solution

A Merchant on the south path who sells two things: Armor, which reduces incoming damage,
and an Enchantment, which increases the Player's existing Weapon's Max Damage.

The Player rolls a Purse at character creation and spends from it. Armor is cheap and
every Player can afford it. The Enchantment is expensive and only some Purses cover it.
Gold is never replenished, so the Merchant can be revisited freely without ever becoming
a source of unlimited equipment — the Purse runs out and that is the end of it.

This makes the south path a preparation step that feeds the north one. Going south first
and buying gear is a genuine strategic choice, and the Player arrives at the Dragon with
a character they shaped rather than one they were dealt.

## User Stories

### Discovering the Merchant

1. As a Player, I want to meet a Merchant when I travel south, so that the south path has
   a reason to exist beyond narrative flavour.
2. As a Player, I want the existing south path narrative to play before the Merchant
   appears, so that the flavour I already knew is preserved rather than replaced.
3. As a Player, I want the Merchant to greet me and introduce his wares, so that I
   understand a transaction is being offered.
4. As a Player, I want to see what the Merchant is selling and what each item costs, so
   that I can decide before committing.
5. As a Player, I want to see how much gold I have while looking at the Merchant's goods,
   so that I do not have to remember a number from character creation.
6. As a Player, I want to see what each item actually does — the Protection value, the
   damage increase — so that I am choosing on mechanics rather than on flavour text.

### Having a Purse

7. As a Player, I want to roll for gold during character creation, so that my Purse is
   established before I need it and feels like part of who my character is.
8. As a Player, I want to roll for gold using the same "type roll" ritual as Strength,
   Agility, and Health Points, so that character creation stays consistent.
9. As a Player, I want my gold shown alongside my other stats, so that I can check it
   whenever I look at my character.
10. As a Player, I want to know that every Purse can afford Armor, so that no die roll
    locks me out of the encounter entirely.
11. As a Player, I want a lucky Purse to open up options an unlucky one does not, so that
    the roll matters.

### Buying Armor

12. As a Player, I want to buy Armor from the Merchant, so that the Dragon's blows hurt me
    less.
13. As a Player, I want the Armor's Protection value stated when I buy it, so that I know
    what I got for my money.
14. As a Player, I want my gold reduced by the Armor's price when I buy it, so that the
    transaction is real.
15. As a Player, I want to see my Armor in my character stats after buying it, so that the
    purchase is visible outside the shop.
16. As a Player, I want to see my Armor listed in the combat stats display when I face the
    Dragon, so that I can see what I am bringing to the fight.
17. As a Player who already owns Armor, I want the Merchant to tell me so rather than
    selling me a second set, so that I do not waste gold.

### Buying the Enchantment

18. As a Player, I want to buy an Enchantment that increases my Weapon's Max Damage, so
    that I can kill the Dragon faster.
19. As a Player, I want the Enchantment applied to the Weapon my Occupation gave me, so
    that I keep the identity I chose at character creation.
20. As a Magician, I want my lightning bolt spell enchanted rather than replaced with a
    sword, so that my character still makes sense.
21. As a Thief, I want my dagger to stay a dagger after enchantment, so that my Occupation
    still reads as itself.
22. As a Player, I want my enchanted Weapon displayed with its enchanted name, so that the
    upgrade is visible in stats and in combat.
23. As a Player, I want the enchanted Weapon's name to read correctly in my language, so
    that it is not a literal English word order pasted onto a translated noun.
24. As a Player, I want my Weapon's new Max Damage shown after enchanting, so that I can
    confirm the increase.
25. As a Player whose Weapon is already enchanted, I want the Merchant to refuse rather
    than take my gold again, so that I cannot pay twice for nothing.

### Affording things

26. As a Player with a small Purse, I want to be told plainly that I cannot afford the
    Enchantment, so that I am not left guessing why nothing happened.
27. As a Player who cannot afford the Enchantment, I want to still be offered the Armor, so
    that a poor roll does not end the encounter.
28. As a Player with a large Purse, I want to buy both the Armor and the Enchantment, so
    that a good roll is rewarded.
29. As a Player, I want to buy one item, see my remaining gold, and then decide about the
    second, so that I can make the choices in sequence rather than all at once.

### Leaving and returning

30. As a Player, I want to leave the Merchant without buying anything, so that I am not
    forced into a transaction.
31. As a Player who left without buying, I want to return south and find the Merchant still
    there, so that hesitating does not cost me the encounter permanently.
32. As a Player who bought one item, I want to return later and buy the other if I can
    afford it, so that the order I bought in does not matter.
33. As a Player who has bought everything, I want the Merchant to tell me he has nothing
    left rather than showing me a menu I cannot use, so that the encounter closes cleanly.
34. As a Player who has run out of gold, I want the Merchant to acknowledge it, so that I
    understand the encounter is over for me.
35. As a Player, I want to go north and fight the Dragon after shopping, so that my
    purchases are actually used.
36. As a Player, I want to skip the Merchant entirely and go straight north, so that the
    existing way of playing still works.

### Armor in combat

37. As a Player wearing Armor, I want a landed blow from the Dragon to deal less damage
    than it would have, so that the Armor does something.
38. As a Player, I want to be told how much damage my Armor absorbed, so that I can see it
    working blow by blow.
39. As a Player, I want a landed blow to always cost me at least some Health Points, so
    that the fight stays dangerous and the game remains losable.
40. As a Player, I want Armor to reduce damage from a blow that landed, not to make me
    dodge more often, so that Armor and Agility remain distinct.
41. As a Player without Armor, I want combat to behave exactly as it did before, so that
    nothing regresses for a Player who skipped the Merchant.

### Language

42. As a Spanish-, French-, or Italian-speaking Player, I want the entire Merchant
    encounter in my language, so that the new content matches the rest of the game.
43. As a Player in any language, I want to choose from the Merchant using the same kind of
    input as the main menu, so that I do not have to guess at English keywords.
44. As a Player, I want invalid input at the Merchant to re-prompt rather than crash or
    silently skip, so that a typo is recoverable.

### Maintenance

45. As a developer, I want the Merchant's prices and affordability rules testable without a
    console, so that the economy can be verified.
46. As a developer, I want the damage-reduction arithmetic testable without controlling the
    dice, so that the rule keeping the game losable is covered.
47. As a developer, I want a test proving every language has the same message keys and the
    same placeholders, so that a typo in one language cannot ship silently.
48. As a developer, I want the Merchant's prices adjustable without editing tests, so that
    rebalancing does not break the suite.

## Implementation Decisions

### New modules

**`Armor`** — a data class holding a type name, a Protection value, and ASCII art. Mirrors
`Weapon` exactly, including being pure data with no behaviour, so that the two pieces of
equipment have the same shape.

**`Merchant`** — owns the price list, affordability checks, and the application of
purchases to a Player. Every method is pure with respect to the console: it takes a Player,
mutates it, and returns a result the caller prints. Prices are supplied through the
constructor with defaults, so tests construct a Merchant with known numbers rather than
hard-coding the live prices into assertions.

The Merchant has no stats and never fights. It is a transaction, not a combat encounter,
and should not be modelled on `Dragon`.

### Modified modules

**`Player`** gains:

- `Gold` — the Purse. Defaults to zero on construction; rolled during character creation.
- `Armor` — nullable, mirroring the existing nullable `Weapon`. Null means unarmored.
- A flag recording whether the Weapon has been enchanted, since Max Damage alone cannot
  distinguish an enchanted dagger from an unenchanted long bow.
- `TakeDamage(int rawDamage)` — see Testing Decisions. Applies Protection, subtracts from
  Health Points, and clamps at zero.

Character creation gains a gold roll, using the same "type roll to continue" prompt ritual
as the existing Strength, Agility, and Health Points rolls.

The stats display gains gold, Armor, and Protection lines.

**`Game`** gains a merchant-encounter handler that owns the console loop, structured to
mirror the existing dragon-encounter handler. The south branch of the adventure loop calls
it after printing the existing south narrative, and — unlike the north branch — does not
end the adventure.

**`Dragon`** delegates damage application to `Player.TakeDamage` instead of subtracting and
clamping inline. This is a behaviour-preserving move for an unarmored Player.

**`Combat`** gains Armor and Protection lines in its combat stats display. This is a second
display site and is easy to miss; without it the Armor is invisible during the only fight
in the game.

### Economy

- Purse is rolled as a d20 plus a floor of 5, giving 6–25 gold.
- Armor costs 5 — affordable to every possible Purse.
- The Enchantment costs 15.
- The Enchantment adds 5 to the Weapon's Max Damage.
- Armor's Protection is 3, against the Dragon's Max Damage of 12.

There is **no cap on the number of purchases**. The Purse is the only limit. This is what
makes the repeatable south path safe: gold is never replenished, so revisiting the Merchant
cannot manufacture value.

The floor on the Purse roll is load-bearing. A bare d20 has a minimum of 1, which would
force Armor to cost 1 gold for it to be reliably affordable.

### Damage reduction

Protection is subtracted from damage that has **already passed the dodge check**. Armor and
Agility are distinct: Agility avoids a blow entirely, Armor blunts one that landed.

A landed blow always deals at least 1 damage. This floor is not a nicety — without it, a
Protection value at or above the Dragon's Max Damage makes the Dragon incapable of dealing
damage and the game unloseable. It must be implemented as an explicit floor rather than
relied upon as an accident of the chosen Protection value.

### Enchantment

The Merchant does not sell a Weapon. He adds Max Damage to the Weapon the Player's
Occupation already gave them, leaving the weapon type unchanged. A flat addition rather
than a fixed value, so the Occupation spread survives — a Thief's dagger stays weaker than
a Fighter's long sword after both are enchanted.

The enchanted Weapon's display name is produced by a **format string with a placeholder**,
one per language, applied to the already-translated weapon name. A translated "Enchanted "
prefix concatenated onto the front is wrong in Spanish, French, and Italian, which place
the adjective after the noun.

### Localization

All new strings go into the existing `dictionary` section of the language data, in all four
languages. **No new section is added.** The message loader throws if any of its six sections
is missing from any language, so a seventh section is a startup crash waiting for the
language someone forgot.

The Armor's name is a single dictionary key rather than a translation map. There is exactly
one Armor; a map for one entry is a liability with no benefit.

Merchant input is **numbered choices**, matching the main menu. This adds no parsing code
and no new failure mode, and works identically in all four languages. Localized word input
— matching how Race and Occupation are entered — was rejected because it requires a new
translation-map section for a three-item menu of goods.

### Interaction flow

Player chooses south → existing south narrative prints → Merchant greets and lists his
goods with prices, alongside the Player's gold → Player picks an item or leaves → purchase
is applied, refused with a reason, or the Player exits → Player returns to the path prompt
and may go south again, or north to the Dragon.

Refusals keep the Player in the shop rather than ejecting them. The Merchant refuses when:
the Player cannot afford the item; the Player already owns Armor; the Player's Weapon is
already enchanted; the Player has no Weapon at all.

That last case is real. The Occupation-to-Weapon assignment has no default branch, so an
unmatched Occupation leaves the Weapon null — the existing attack logic already guards
against this, and the Merchant must too, refusing rather than throwing.

## Testing Decisions

### What makes a good test here

Test external behaviour, not implementation. Assert that a Player with 6 gold cannot buy
the Enchantment — not that some internal comparison was performed. Assert that a landed
blow costs at least 1 Health Point — not that a particular arithmetic expression was
evaluated.

The constraint shaping everything below: **the dice cannot be controlled.** `Player`
constructs its own die as a hardcoded private field, and the die's roll method is neither
virtual nor behind an interface. No test can make the Dragon roll a chosen damage value.
Any logic left inline inside the attack methods is therefore untestable, which is why the
two seams below exist.

### Seams

Two new seams, deliberately kept to two:

**`Merchant`** — the whole transaction. Affordability, gold deduction, applying Armor and
the Enchantment, and every refusal path. Pure with respect to the console, so it can be
driven directly.

**`Player.TakeDamage(int rawDamage)`** — the whole of damage application: Protection
subtraction, the minimum-damage floor, the Health Points subtraction, and the clamp at
zero. Chosen over a narrower seam on `Armor` because it consolidates behaviour currently
split across the reduction and the clamp, and because it keeps `Armor` a pure data class
matching `Weapon`.

Two existing seams are reused with no new surface: `Dragon.Attack` for a statistical check,
and `Messages` for the cross-language parity test.

### Coverage

| Area | Asserts |
| --- | --- |
| `Armor` construction | Properties round-trip. Mirrors the existing weapon construction test |
| `Player.TakeDamage` boundaries | Maximum raw damage is reduced by exactly Protection; a raw value below Protection still costs 1; a raw value of 1 still costs 1 |
| `Player.TakeDamage` unarmored | Damage passes through undiminished — proves no regression for a Player who skipped the Merchant |
| `Player.TakeDamage` clamp | Health Points never go below zero |
| `Merchant` affordability | The minimum possible Purse affords Armor and not the Enchantment; the maximum affords both |
| `Merchant` purchase | Gold is deducted by the correct amount; Protection is applied; Max Damage increases by the Enchantment amount |
| `Merchant` refusals | Second Armor; second Enchantment; null Weapon; insufficient gold. Each leaves the Player unchanged, including gold |
| `Merchant` sequencing | Buying Armor then the Enchantment, and the reverse, reach the same final state |
| Statistical integration | A large number of armored attacks through the existing attack path; damage always lands within the expected reduced band and never at zero |
| Message parity | Every language has identical key sets per section, and identical placeholder sets per key, compared against English |
| `Player` defaults | A newly constructed Player has zero gold and null Armor |

### Prior art

The construction tests follow the existing weapon construction test. The per-language test
setup follows the existing helper that builds a `Messages` for a named language. The
"does not throw in each language" smoke tests provide the pattern for exercising the new
merchant strings across all four languages.

### The parity test

This is the highest-value test in the plan and it covers more than this feature. ADR-0001
lists it as an unfinished follow-up and records that Italian was verified **by hand**. This
change adds roughly 60 entries across four languages, several carrying placeholders. A
dropped placeholder throws a formatting exception mid-purchase, for one language only.
Key-count parity alone would not catch it — ADR-0001 says so explicitly. The test also
retroactively protects Italian, which ADR-0001 admits is currently unguarded against
regression.

## Out of Scope

**Making the dice injectable.** The architecturally correct fix, and the reason combat is
untestable across the board. It touches `Player`, `Dragon`, and `Combat`, which is a blast
radius exceeding a merchant feature. Tracked as a separate follow-up.

**The Halfling negative-Health-Points bug.** Health Points are rolled as a d20 plus a
Strength modifier, and a Halfling's modifier is negative, so an unlucky Halfling starts the
game already dead. Combat only tests for defeat *after* the Dragon's turn, so such a Player
still gets one swing. Predates this change; Armor cannot save them. Separate ticket.

**Race- or Occupation-modified starting gold.** Would address the fact that a Thief gains
the most from the Enchantment while being no likelier to afford it. Fits the existing
design language, since Strength and Agility are already modified by Race. Deferred.

**Any second Armor, second Merchant, or item beyond the two.** The economy is tuned for
exactly two goods.

**Selling items back, haggling, or any gold income.** There is no economy beyond the single
Purse roll.

**Health restoration.** The Merchant sells no potions. A Player who somehow arrives injured
stays injured.

**Splitting the language data into per-language files.** ADR-0001 rejected this and flagged
roughly six languages as the point to revisit. This change grows the file but does not
cross that line.

**Playtesting and rebalancing the numbers.** Protection 3 against 1–12 is a reasoned guess,
not a tuned value.

## Further Notes

**Read ADR-0002 before implementing.** It records the alternatives rejected and why —
percentage-based reduction, an armor die, Armor as an Agility bonus, selling a weapon
instead of an enchantment, and a localized merchant input map. Several are things an
implementer would naturally reach for.

**The two lines that will look arbitrary later** are the minimum-damage floor and the floor
on the Purse roll. Both have a paragraph in ADR-0002 explaining what breaks without them.
Neither should be "simplified" away.

**Armor as an Agility bonus is the trap to watch for.** It is cheaper to implement — it
needs no new combat code at all, riding the existing dodge check. It is also thematically
backwards and quietly dangerous: Agility already carries a racial bonus for Elves and
Halflings, and the dodge is a d20 check, so an armored Elf reaching an Agility of 20 becomes
untouchable. Rejected in ADR-0002.

**The dilemma this feature was pitched on only exists for some Players.** Roughly 45% can
afford Armor only, 25% face a real either/or, and 30% can buy both. If playtesting shows
the choice should bite more often, raising the Enchantment price tightens the "both" band
without touching any logic. Accepted deliberately; see ADR-0002.

**The distribution of the flat reduction is not uniform.** Subtracting 3 from a 1–12 roll
cuts small blows proportionally hard and large ones lightly. Armor blunts chip damage more
than it blunts a heavy hit. That is a property of flat reduction, chosen knowingly over
percentage reduction, and it is not a bug to be corrected.
