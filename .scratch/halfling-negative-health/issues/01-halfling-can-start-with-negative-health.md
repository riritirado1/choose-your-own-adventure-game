# 01 — A Halfling can start the adventure with negative Health Points

**What to build:** A fix for character creation producing a Player who is already dead
before the game begins.

Health Points are rolled as a twenty-sided die plus the Strength modifier. For most Races
that modifier is positive, but a Halfling's is **subtracted** — the Race trades Strength for
Agility. The modifier itself is a four-sided die roll.

So a Halfling who rolls 1 for Health Points and 4 for the modifier starts with **−3 Health
Points**. Nothing in character creation notices. The Player is shown their stats, sees a
negative number, and continues.

It gets worse in combat. The combat loop only tests for the Player's defeat *after* the
Dragon has taken its turn, so a Player who is dead on arrival still gets one swing at the
Dragon first — and could in principle win the game from negative health if that swing lands
well. If it does not, they die to the first blow they take regardless of what it rolled.

This predates the merchant work and is not caused by it. Armor cannot save such a Player;
Protection reduces incoming damage but does nothing about starting below zero.

**Open question — needs a decision before this is agent-ready.** There are at least three
defensible fixes and they produce different games:

- Clamp Health Points to a minimum of 1 after rolling. Smallest change; a very unlucky
  Halfling is fragile but alive.
- Re-roll until the result is positive. Keeps the distribution's shape above the floor but
  quietly changes the odds.
- Apply the Strength modifier to Health Points only when it improves them, treating the
  Halfling penalty as applying to Strength alone. Arguably what was intended, but it changes
  Halfling balance across the board.

There is also a related question worth settling at the same time: should the combat loop
check for defeat *before* the first exchange, so a Player at zero or below never gets a
turn?

**Blocked by:** None — can start immediately once the fix is chosen.

**Status:** needs-triage

- [ ] A decision is recorded on which fix to apply
- [ ] No combination of Race and dice rolls can produce a Player with Health Points below 1
      at the end of character creation
- [ ] A test covers the worst case directly — the minimum Health Points roll combined with
      the maximum Halfling penalty
- [ ] Halflings remain meaningfully distinct from other Races; the fix does not quietly
      delete the trade-off the Race is built on
- [ ] A decision is recorded on whether combat should check for defeat before the first
      exchange
