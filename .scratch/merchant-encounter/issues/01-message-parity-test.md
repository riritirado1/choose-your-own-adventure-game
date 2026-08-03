# 01 — Cross-language message parity test

**What to build:** A test that fails the build if any supported language drifts out of step
with English — either by missing a message key or by carrying a different set of
placeholders for the same key.

Every user-facing string in this game comes from the language data file, which holds six
sections per language. Today nothing checks that those sections agree with each other.
ADR-0001 records that Italian was verified **by hand** against English, and lists this test
as an unfinished follow-up. It also notes that Italian currently has no automated
protection against regression at all.

The failure this prevents is specific and nasty: a key whose English text has a `{0}`
placeholder but whose translation dropped it throws a formatting exception **at the moment
the string is used, for that language only**. A missing key degrades gracefully — the
lookup returns the key name in brackets — but a mismatched placeholder crashes. Counting
keys does not catch it.

Land this before the merchant work adds roughly 60 new entries across four languages, and
those entries get written with the test already watching.

**Blocked by:** None — can start immediately.

**Status:** done

- [x] For every supported language, every section has exactly the same key set as English —
      no missing keys, no extra ones
      — **amended during implementation.** True for `dictionary`, `displayRaceMap`,
      `displayOccupationMap`, and `displayWeaponMap`. It is *not* true for `raceMap` and
      `occupationMap`, which are keyed by localized input words (`humano`, `guerrero`) and
      map onto canonical English values; their keys differ between languages by design, so
      a literal key-parity check would fail on correct data. ADR-0001 records the right
      invariant for those two — "canonical values match English, identical sets" — and that
      is what the test asserts for them.
- [x] For every key, the set of placeholder indices in the translated string matches the
      English string's set
- [x] The test enumerates languages from the language data itself, so a fifth language added
      later is covered without editing the test
- [x] Failures name the language, the section, and the offending key — a bare pass/fail is
      not enough to act on
- [x] The test passes against the current four languages, or any failure it exposes is
      fixed as part of this ticket
      — passes; no existing drift was found, so no data was changed.
- [x] No production code changes

**Built:** `CYOATests/MessageParityTests.cs`. 13 test cases (1 + 4 per translated language);
suite went 94 → 107.

**Known limit, deliberately not closed:** the input-map check compares value *sets*, so a
swapped mapping — `umano` → Elf, `elfo` → Human — has an unchanged value set and passes.
Catching that needs per-language knowledge of what each word means; this test is not a
substitute for translation review. Recorded in the file's summary comment.
