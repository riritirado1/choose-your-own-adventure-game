# CLAUDE.md

A .NET console Choose Your Own Adventure game. Source `.cs` files live at the repo root alongside `Program.cs` (top-level statements, no namespaces — see `README.md`). Tests live in `CYOATests/`. Run with `dotnet run`; build with `dotnet build`.

## Agent skills

### Issue tracker

Issues and specs live as markdown files under `.scratch/<feature-slug>/` in this repo — not GitHub Issues. See `docs/agents/issue-tracker.md`.

### Triage labels

The five default triage roles, each recorded as a `Status:` line in the issue file. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context — one `CONTEXT.md` and one `docs/adr/` at the repo root. See `docs/agents/domain.md`.
