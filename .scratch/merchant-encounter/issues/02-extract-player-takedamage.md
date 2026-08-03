# 02 — Extract `Player.TakeDamage` and route the Dragon through it

**What to build:** A single place where damage is applied to a Player, replacing the
subtract-and-clamp the Dragon currently does inline during its attack.

This is a prefactor and it changes no behaviour. Combat must play exactly as it does today:
same hit checks, same dodge checks, same damage, same narration, same endings. The point is
to create the seam that Armor's Protection will slot into, so that ticket 04 becomes a
small change to one tested method rather than surgery inside an untestable attack routine.

Why the seam is needed at all: the dice cannot be controlled in tests. `Player` constructs
its own die as a hardcoded private field, and the roll method is neither virtual nor behind
an interface, so no test can make the Dragon roll a chosen damage value. Anything left
inline inside the attack path is untestable by construction. `TakeDamage` takes an already-
rolled damage amount, so it is fully deterministic.

Take damage as a parameter and return nothing meaningful yet — the narration of *how much*
was absorbed arrives with Armor in ticket 04.

**Blocked by:** None — can start immediately.

**Status:** done

- [x] A Player exposes a method that takes a raw damage amount and applies it to Health
      Points
      — `Player.TakeDamage(int rawDamage)`, returning void. Ticket 04 adds the return
      value carrying how much Armor absorbed.
- [x] Health Points never fall below zero, preserving today's clamping behaviour
- [x] The Dragon's attack calls this method instead of subtracting and clamping itself
- [x] Combat behaviour is unchanged — the full existing test suite passes untouched
      — 107 pre-existing tests still pass, none modified. Suite is 112 with the 5 new ones.
- [x] A manual playthrough reaches both victory and defeat with the same narration as before
      — see "Verification" below.
- [x] Tests cover: ordinary damage reduces Health Points by exactly that amount; damage
      exceeding remaining Health Points clamps to zero rather than going negative; zero
      damage leaves Health Points untouched
      — plus damage exactly equal to remaining Health Points, and repeated blows
      accumulating.

**Built:** `Player.TakeDamage` in `Player.cs`; `Dragon.Attack` now calls it. 5 tests added
to `CYOATests/PlayerTests.cs`.

**Doc conflict surfaced, not resolved — needs a decision before ticket 04.** ADR-0002 puts
Protection and the minimum-damage floor on `Armor.Reduce(int rawDamage)`, "a pure function
returning the reduced amount", and writes its whole test plan against `ArmorTests — Reduce
boundaries`. `spec.md` deliberately overrode this, choosing `Player.TakeDamage` "over a
narrower seam on `Armor` … because it keeps `Armor` a pure data class matching `Weapon`."
The code follows `spec.md`. The ADR was never amended and, as written, will send the
ticket-04 implementer to the wrong seam. Either amend ADR-0002 or supersede it. A pointer
is in the `TakeDamage` doc comment so the code does not silently disagree with the ADR.

**Verification:** the pre-change commit was built in a separate worktree and both builds
driven through scripted playthroughs. Both reached victory and defeat. Because the dice
cannot be seeded, the outputs were compared by normalizing every number and diffing the
union of distinct narration lines across 80 runs of each build — the comparison is of
narration *shape*, not of a single seeded transcript.
