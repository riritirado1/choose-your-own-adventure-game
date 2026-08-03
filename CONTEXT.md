# Context

The glossary for this game's domain. Terms here are the canonical vocabulary — use them
in code, issues, tests, and message keys. This file describes *what things mean*, never
how they are implemented.

## Character

**Player** — the character the person at the keyboard controls. Created once per
adventure, with a Race, an Occupation, and rolled stats. Distinct from the *person
playing*; when we say "the player chose south" we mean the person, when we say "the
Player has 12 Health Points" we mean the character.

**Race** — Human, Elf, Dwarf, or Halfling. Chosen at character creation. Modifies rolled
stats. Accepted in any supported language and normalized to a canonical English value.

**Occupation** — Fighter, Magician, Thief, or Archer. Chosen at character creation.
Determines the Player's starting Weapon.

**Dragon** — the game's single antagonist. There is exactly one, named Smolderfang,
encountered on the north path. Not a category of creature: the Dragon.

## Stats

**Strength** — determines whether an attack connects. An attack hits when the attack roll
is less than or equal to the attacker's Strength.

**Agility** — determines whether an incoming attack is dodged. A dodge succeeds when the
defense roll is less than or equal to the defender's Agility. A successful dodge negates
the blow entirely.

**Health Points** — damage capacity. At zero or below, the character is defeated.

## Equipment

**Weapon** — what a character attacks with. Its Max Damage is the upper bound of the
damage roll, not a fixed amount. Every Occupation starts with one.

**Armor** — equipment that reduces incoming damage. Distinct from Agility: Agility avoids
a blow entirely, Armor blunts one that has already landed. A Player has at most one.

**Protection** — the Armor's damage-reduction value, subtracted from damage that has
already gotten past the dodge. A landed blow always deals at least 1 damage, so no amount
of Protection makes a character immune.

## The merchant encounter

**Merchant** — the trader met on the south path. Sells Armor and Enchantment. Has no
stats and never fights; the Merchant is a transaction, not an encounter in the combat
sense. Sells each of his goods to a given Player at most once.

**Enchantment** — a permanent increase to an existing Weapon's Max Damage, bought from
the Merchant. Not a Weapon itself: the Player keeps the Weapon their Occupation gave
them, which is why a Magician's lightning bolt spell can be enchanted without becoming
a sword. A Weapon is either enchanted or it is not; there are no degrees.

**Purse** — the gold the Player carries. Rolled at character creation and never
replenished; there is no income in this game. The Purse is the only limit on what the
Player can acquire — there is no separate cap on purchases.
