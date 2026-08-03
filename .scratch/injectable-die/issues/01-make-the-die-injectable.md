# 01 — Make the Die injectable so combat can be tested deterministically

**What to build:** A way for tests to supply a die that returns chosen values, so that
combat logic can be asserted rather than sampled.

Right now none of it can be. `Player` constructs its own die as a hardcoded private field.
The Dragon at least accepts one through its constructor, but the roll method is neither
virtual nor behind an interface, so a test cannot substitute anything. There is no way to
write "the Dragon rolls 12 damage against Protection 3, assert the Player lost 9 Health
Points."

The consequence shows up across the whole test suite. Every piece of combat arithmetic —
hit checks against Strength, dodge checks against Agility, damage rolls, the Halfling stat
penalties, the Dragon's randomised taunt selection — is either untested or tested only
statistically by running it many times and asserting a range. Statistical tests are slow,
they can pass while a boundary is broken, and they cannot distinguish "the floor works" from
"the floor was never reached in a thousand draws."

The merchant work routes around this by extracting a pure damage-application method that
takes an already-rolled amount. That is a good seam and worth keeping, but it is a
workaround. Each new piece of combat logic needs its own extracted seam, and the underlying
randomness stays untestable.

This is the architecturally correct fix and it was deliberately kept out of the merchant
tickets — it touches Player, Dragon, and Combat, which is a blast radius well beyond a
merchant feature. ADR-0002 records that reasoning.

**Open question — needs a decision before this is agent-ready.** Interface or virtual
method? An interface is the conventional answer and makes fakes trivial, but it introduces
the codebase's first abstraction of that kind into a project that has deliberately stayed
concrete — no namespaces, top-level statements, everything in the root folder. A virtual
roll method is a smaller conceptual step and enough for a subclass-based fake. Worth
deciding explicitly rather than defaulting.

Also to settle: whether Player should take a die through its constructor, which changes
every place a Player is created, or expose a way to swap it afterwards.

**Blocked by:** None — can start immediately once the approach is chosen.

**Status:** needs-triage

- [ ] A decision is recorded on interface versus virtual method, and on how a Player
      receives its die
- [ ] A test can supply a die returning a chosen sequence of values
- [ ] Existing production behaviour is unchanged — the game still rolls real dice
- [ ] The full existing test suite passes untouched
- [ ] At least one previously untestable behaviour gains a deterministic test, proving the
      seam works — a hit check at exactly the Strength boundary is a good candidate
- [ ] Any statistical tests that a deterministic test now supersedes are replaced rather
      than left alongside
