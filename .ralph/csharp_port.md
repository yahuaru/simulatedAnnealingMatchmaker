# Task: Port Python SimulatedAnnealingMatchmaker to C#

## Goals
- Single-threaded only (remove all multiprocessing/threading code)
- Same algorithm, same behavior
- Simple, minimal C# without over-engineering
- Preserve domain model, conditions, actions, queue, and matchmaker logic

## Checklist
- [x] Core domain models (Player, Division, Team, BattleGroup)
- [x] Conditions (ICondition + 4 implementations)
- [x] Actions (ActionBase + 6 implementations)
- [x] Queue system (Queue, QueueManager, key builders)
- [x] Rules system (RulesState, IRulesCollection, Base/WaitTime, builders, director)
- [x] GroupCollector (Simulated Annealing loop)
- [x] SimpleMatchmaker (entry point)
- [x] Tests (unit tests for battle group collection)
- [x] Verify compilation / basic sanity — dotnet build clean, 0 warnings, tests pass

## Notes
- `csharp_port/Matchmaker/` is the library, `csharp_port/Matchmaker.Tests/` is a console test runner.
- Multiprocessing code was omitted entirely.
- Two Python-level bugs (queue key builder init passing rules_keys instead of rules) were corrected during port to keep the code functional.
- `WaitTimeRulesBuilder` path is implemented but not exercised by tests; it mirrors the original intent.
