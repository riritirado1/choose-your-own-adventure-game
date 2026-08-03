# 2. Merchant encounter, Armor, and flat damage reduction

- **Status:** Accepted — implemented (see Amendments)
- **Date:** 2026-08-03
- **Deciders:** Raul Tirado

## Context

The south path was a dead end. `Game.cs` printed `south_path_narrative` and returned to
the path prompt, so a player could walk south indefinitely with nothing consumed and
nothing gained. North was the only path with content, and it ended the game.

We wanted a merchant on the south path selling two things: armor that increases
protection, and a magical weapon that increases damage. That one-sentence requirement
turned out to assume three things the game did not have.

**There was no currency.** `Player` carried Name, Race, Occupation, Strength, Agility,
Health Points, and a Weapon. Nothing to spend.

**There was no armor, and combat had no damage-reduction step.** `Dragon.Attack` resolved
an attack in three stages: a hit check against Strength, a dodge check against Agility,
and a damage roll subtracted whole from Health Points. The dodge was binary — the Player
took everything or nothing. There was no arithmetic anywhere for "reduce a blow that
landed," so armor was not a number to adjust but a mechanic to add.

**The south path was repeatable.** Anything given away there could be collected twice.

A fourth constraint came from ADR-0001: all user-facing text lives in
`language_data.json` across four languages, and `Messages.ReadDictionary` throws if any
of its six sections is missing from any language. Every string this feature adds costs
four entries, and every new *section* is a startup crash waiting for the language you
forgot.

## Decision

### The Purse gates everything

`Player` gains `Gold`, rolled at character creation as `Roll(20) + 5` — a purse of 6 to
25. Armor costs 5, the Enchantment 15. The Player may buy anything they can pay for,
with **no separate cap on the number of purchases**. The Purse is the only limit.

This is what makes the repeatable south path harmless. Gold is never replenished — there
is no income in this game — so returning to the Merchant cannot manufacture value. A
purchase cap would be a second mechanism guarding an invariant the Purse already holds.

The `+ 5` floor is not decoration. A bare `Roll(20)` has a minimum of 1, which would
force armor to cost 1 gold for it to be reliably affordable. The floor buys honest
prices, and it guarantees every Player can afford armor:

| Purse roll | Purse | Can afford | Share |
| --- | --- | --- | --- |
| 1–9 | 6–14 | Armor only | 45% |
| 10–14 | 15–19 | Armor **or** Enchantment | 25% |
| 15–20 | 20–25 | Both | 30% |

### Armor is flat damage reduction with a floor

A new `Armor` class mirrors `Weapon` — `Type`, `Protection`, `AsciiArt`. `Player` gains a
nullable `Armor`. Protection is **3** against the Dragon's 1–12 claws, applied after the
dodge fails:

```
damage = Math.Max(1, damage - Armor.Protection)
```

The `Math.Max(1, ...)` is the most important line in the feature. Without it, a Protection
value at or above the Dragon's Max Damage of 12 makes the Dragon **mathematically
incapable of dealing damage** and the game unwinnable for it — unloseable for the Player.
The floor makes that impossible at any tuning value.

### The Enchantment upgrades the Weapon the Player already has

The Merchant does not sell a weapon. He adds **+5 Max Damage** to the Weapon the Player's
Occupation gave them, leaving `Type` unchanged.

This is a deliberate reframe of the original request, and it exists to solve a problem a
sold weapon cannot: **a Magician's weapon is a lightning bolt spell.** Selling a
spellcaster a sword is incoherent, and a single fixed magical weapon has no answer for it.

`+5` rather than a flat value of 15 preserves the Occupation spread — dagger 6→11, long
sword 12→17 — so the choice made at character creation still means something after the
shop. Setting every enchanted weapon to 15 would converge all four Occupations on the
same character.

### Structure

- **`Armor`** — data class mirroring `Weapon`.
- **`Merchant`** — owns prices, affordability, and applying a purchase. Prices come
  through the constructor with defaults so tests can construct a merchant with known
  numbers instead of hard-coding 5 and 15 into every assertion.
- **`Game.HandleMerchantEncounter`** — the `Console` loop, mirroring
  `HandleDragonEncounter`.
- **`Armor.Reduce(int rawDamage)`** — a pure function returning the reduced amount.

That last one is a testability seam, not decoration. See "Testing" below.

### Numbered menu, one dictionary key for the armor

The Merchant menu takes `1` / `2` / `3`. Race and Occupation accept localized words
through `raceMap` and `occupationMap`, and matching that would have been more consistent
with character creation — but it means a seventh section in `language_data.json`, present
in all four languages or the game throws at startup. A three-item menu of goods does not
justify that. Numbers need no parsing code and work identically in every language.

For the same reason the armor's name is a single `dictionary` key rather than a
`displayArmorMap`. There is exactly one Armor; a map for one entry is a section-shaped
liability.

### The enchanted weapon's display name is a format string

Rendered as `string.Format(GetMessage("enchanted_weapon_format"), TranslateWeaponForDisplay(Type))`.

The obvious implementation — a translated `"Enchanted "` prefix concatenated onto the
translated weapon name — is **grammatically wrong in three of our four languages**.
Spanish, French, and Italian place the adjective after the noun: *espada larga encantada*,
not *encantada espada larga*. A format string lets each language order its own words at
the same cost of one key per language.

## Alternatives considered

**Free items, no currency.** The Merchant gives one item and the cost is purely
opportunity. Simplest, and it adds no second concept. Rejected because a free item on a
repeatable path means going south twice and taking both — the trade-off would have had to
be enforced by a boolean flag on `Player`, which is a rule the fiction does not explain.
Gold explains itself.

**Percentage damage reduction** instead of flat. It has one real advantage: it cannot be
tuned into invincibility, so it needs no floor. Rejected on three grounds. Its central
virtue — scaling across enemies of wildly different damage — has no application in a game
with exactly one enemy whose weapon is hardcoded as `Roll(12)`. It forces float
arithmetic and a rounding rule into a codebase that is `int` end to end, and truncation
sends 1 damage to 0 so the floor is needed anyway. And "Protection: 25%" needs a display
format decided in four languages, where "Protection: 3" does not.

**An armor die** — `damage -= Roll(Armor.Protection)` — which is arguably the most
idiomatic option, since every other quantity in this game is a die roll, and it gives a
variable number to narrate. Rejected because the Dragon's attack already passes three
random gates before damage is applied. A fourth makes outcomes mushier, and flat
reduction is the only deterministic anchor in a very swingy fight.

**Armor as an Agility bonus,** which would have required *zero* new combat code by riding
the existing `defenseRoll <= player.Agility` check. Rejected as both thematically
backwards — armor makes you harder to hurt, not nimbler — and quietly dangerous: Agility
already carries a racial bonus for Elves and Halflings, and the dodge is a d20 check, so
an armored Elf reaching Agility ≥ 20 becomes **literally untouchable**. The same
unloseable bug as unfloored flat reduction, but arrived at through a stat we did not
think we were changing.

**Armor as bonus Health Points.** Honest and safe, but that is a bigger health bar, not
protection, and it is invisible during the fight — nothing to narrate when a blow lands.

**One fixed magical weapon for everyone,** or **four occupation-flavored weapons.** The
first cannot arm a Magician coherently. The second solves that correctly but costs 16
`displayWeaponMap` entries and four ASCII art strings for a feature whose value is one
integer.

**Localized merchant input** via a `merchantMap` section — see above.

## Consequences

### Positive

- The south path has content and a reason to exist, and it now feeds the north path:
  the Merchant is a *preparation* step before the Dragon.
- Armor is a real mechanic with a name, a value, and a place in the combat narration,
  rather than a stat bonus in disguise.
- The Occupation choice survives the shop. A Thief who buys the Enchantment is still a
  Thief.
- `Merchant` and `Armor.Reduce` are pure and console-free, so the money and the arithmetic
  are both testable — a first for combat logic in this repo.
- No new section in `language_data.json`, so `Messages.cs` is untouched and ADR-0001's
  "a new language is a data change" property is preserved.

### Negative / accepted trade-offs

- **The armor-versus-weapon dilemma only exists for 25% of players.** For 45% there is no
  choice (armor only) and for 30% there is no choice (both affordable). If the dilemma is
  the point rather than the shopping, the Enchantment price rises to 18 and the "both"
  band shrinks to 15%. We chose the friendlier distribution.
- **The Enchantment is luck-gated, and the Occupation that needs it most is not
  compensated.** A Thief's dagger gains the most from +5, but a Thief is exactly as likely
  as a Fighter to roll a purse that cannot afford it. Modifying gold by Race or Occupation
  — the way Strength and Agility already are — would fix this and was left out of scope.
- **~60 new strings across four languages,** with no native speaker reviewing any of them.
  ADR-0001 already noted that a wrong translation ships silently, since `GetMessage`
  signals a *missing* key but not an incorrect one.
- **`language_data.json` grows past ~480 lines,** further into the range where ADR-0001's
  rejected per-language-file alternative starts looking correct.
- **Armor must be displayed in two places** — `Player.DisplayStats` and
  `Combat.GetCombatStatsDisplay`. Missing the second makes the armor invisible during the
  only fight in the game.
- **Protection 3 against 1–12 is a guess.** Mean damage falls from 6.5 to 4.0, roughly a
  38% cut, which extends the fight by about half again. It has not been playtested.

## Testing

The `Math.Max(1, ...)` floor cannot be tested where it naturally lives. `Player`
constructs its own `Die` as a hardcoded private field, and `Die.Roll` is neither virtual
nor behind an interface, so no test can make the Dragon roll a chosen damage value. Left
inline in `Dragon.Attack`, the single line that can void the game's win condition would
ship with no coverage at all.

Hence `Armor.Reduce(int)` as a pure function. The plan:

| Test | Asserts |
| --- | --- |
| `ArmorTests` — constructor | Mirrors `WeaponTests`: properties round-trip |
| `ArmorTests` — `Reduce` boundaries | `Reduce(12) == 9`, `Reduce(3) == 1`, `Reduce(1) == 1` |
| `MerchantTests` — affordability | A 6-gold Player affords Armor, not the Enchantment |
| `MerchantTests` — purchase | Gold is deducted; Protection and +5 Max Damage are applied |
| `MerchantTests` — refusals | Second Armor, second Enchantment, null Weapon, insufficient funds |
| Statistical integration | 1,000 armored attacks; damage always within 1–9 |
| `MessagesTests` — parity | Key sets and `{n}` placeholder sets match English, all languages |
| `PlayerTests` | `new Player()` has `Gold == 0` and null `Armor` |

The parity test is the one that pays for itself immediately. ADR-0001 lists it as an
undone follow-up and records that Italian was verified **by hand**. This change adds
several new `{0}` placeholders, and a dropped one throws `FormatException` mid-purchase
for a single language. Key-count parity would not catch it. The test also retroactively
covers Italian, which ADR-0001 admits is currently unprotected against regression.

## Edge cases settled

| Case | Resolution |
| --- | --- |
| Player bought both, returns south | Merchant has nothing left; message, no menu |
| Buys Armor while already armored | Refused, with a message |
| Enchants an already-enchanted Weapon | Explicitly guarded. Pricing already makes it unaffordable — two Enchantments cost 30 against a maximum purse of 25 — but that is an accident of tuning, not a rule, and must not be relied on |
| `Player.Weapon` is null | `AssignWeaponByOccupation` has no default case, so an unmatched Occupation leaves it null. `Player.Attack` already guards this; the Merchant refuses the Enchantment rather than throwing |
| Cannot afford the Enchantment | Message, stay in the shop, Armor still offered |
| Existing `south_path_narrative` | Kept. Printed first, then the Merchant appears |

## Amendments

**2026-08-03 — the damage-reduction seam moved from `Armor.Reduce` to
`Player.TakeDamage`.** The merchant spec overrode this decision before either was built,
and the Armor implementation followed the spec. Where "Structure" above lists
`Armor.Reduce(int rawDamage)` and "Testing" lists an `ArmorTests — Reduce boundaries`
row, read `Player.TakeDamage(int rawDamage)` and `PlayerTests` instead.

The reasoning for the move: `TakeDamage` consolidates behaviour that `Armor.Reduce` would
have split across two places — the Protection subtraction and the minimum-damage floor on
one side, the Health Points subtraction and the clamp at zero on the other — and it keeps
`Armor` a pure data class matching `Weapon`. Nothing about the arithmetic changed:
`Math.Max(1, damage - Protection)` is still the line that keeps the game losable, and it
is still the most important line in the feature.

`TakeDamage` also returns the damage it actually applied, so `Dragon.Attack` can narrate
what the Armor absorbed and report the Health Points really lost rather than the roll
behind them.

**Menu numbering.** "Numbered menu" above describes a `1` / `2` / `3` menu, which assumed
both goods shipped together. The Armor-only shop was `1` (buy) / `2` (leave); the
Enchantment ticket inserted the third option and renumbered, so the shop is now `1`
(armor) / `2` (enchantment) / `3` (leave) as originally described. The decision — numbers
rather than a localized `merchantMap` section — is unchanged.

**2026-08-03 — the enchanted-weapon format string sidesteps gender agreement rather than
solving it.** "The enchanted weapon's display name is a format string" above says a format
string "lets each language order its own words." It does, but it does not let a language
*agree* with the noun: one Spanish string cannot cover both *espada larga* (feminine) and
*arco largo* (masculine), and the same holds in Italian. The shipped strings are therefore
invariant post-nominal phrases — Spanish and Italian both use `{0} con la runa`, picking up
the merchant's own rune fiction, and French uses `{0} magique`, which happens to be
invariant in gender. English keeps the adjective in front.

The rune phrasing also dodges a second trap. The obvious noun — *encantamiento*,
*incantesimo* — collides with the Magician's weapon, whose Italian name is *incantesimo di
fulmine*: "{0} con incantesimo" renders that as *incantesimo di fulmine con incantesimo*.
Any future language needs a modifier that reads well after a spell as well as after a
sword. Word order, the thing the format string was chosen for, is correct in
all four. A fifth language with grammatical gender needs the same treatment; the only
alternative is a display map keyed by weapon, which is the sixteen-entry cost the ADR
already rejected.

## Follow-ups

- **Bug, predates this change:** a Halfling can start with negative Health Points.
  `HealthPoints = Roll(20) + strengthModifier`, and a Halfling's modifier is `-Roll(4)`,
  so a 1 on the d20 against a 4 gives −3. `Combat.StartCombat` only tests
  `HealthPoints <= 0` *after* the Dragon's turn, so a Player who is dead on arrival still
  gets one swing. Armor cannot save them.
- **Make `Die` injectable** — an `IDie` interface or a virtual `Roll` — so the whole combat
  loop becomes deterministically testable rather than just the seams we extract around it.
  The architecturally correct fix, deliberately not bundled here; the blast radius across
  `Player`, `Dragon`, and `Combat` exceeds a merchant feature.
- **Consider Race- or Occupation-modified starting gold,** addressing the Thief problem
  noted above and matching how Strength and Agility are already modified.
- **Playtest Protection 3.** Tune against the Dragon's 1–12 once the fight has actually
  been played armored.
