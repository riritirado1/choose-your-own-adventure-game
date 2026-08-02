# 03 — Player rolls and displays a Purse

**What to build:** The Player rolls for gold during character creation and can see how much
they have. Nothing to spend it on yet — that arrives in ticket 04.

The Purse is rolled as a twenty-sided die plus a floor of 5, giving 6 to 25 gold. The floor
is deliberate and must not be dropped: a bare d20 has a minimum of 1, which would force the
Armor in ticket 04 to cost a single gold piece for it to be reliably affordable. With the
floor, every possible Purse can afford Armor and prices can be honest numbers. ADR-0002
explains this.

Gold is rolled once and never replenished. There is no income in this game, and that is
what makes the repeatable south path safe in later tickets.

The roll should use the same "type roll to continue" ritual as Strength, Agility, and Health
Points, so character creation stays consistent rather than having one stat that silently
appears.

**Blocked by:** None. Recommended after ticket 01, so the new strings are written with the
parity test already watching — but not a hard dependency.

**Status:** done

- [x] A Player carries an amount of gold, defaulting to zero on a newly constructed Player
- [x] Character creation prompts for a gold roll using the same ritual as the existing stat
      rolls
- [x] The rolled Purse is always between 6 and 25 inclusive
- [x] Gold appears in the character stats display
- [x] All new strings exist in English, Spanish, French, and Italian, and the parity test
      passes
- [x] The existing test asserting a new Player's default values is extended to cover gold
- [x] Character creation still works end to end in all four languages
