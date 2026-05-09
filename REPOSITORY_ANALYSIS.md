# Repository Analysis: SimulatedAnnealingMatchmaker

## Overview

SimulatedAnnealingMatchmaker is a Python implementation of a multiplayer matchmaking system using **Simulated Annealing** optimization. It assembles balanced battle groups (teams) from a queue of player divisions while respecting configurable constraints: team size, player type balance, player level difference, and total group size.

| Property | Value |
|----------|-------|
| Language | Python |
| Total lines (src/) | ~1,178 |
| Architecture | Modular with multiprocessing support |
| Algorithm | Simulated Annealing with penalty-based conditions |

---

## Directory Structure

```
src/
├── battle_group/              # Core domain models
│   ├── battle_group.py        # Immutable battle group container
│   ├── division.py            # Group of players queueing together
│   ├── team.py                # Aggregated divisions for one side
│   └── __init__.py
├── collector/                 # Simulated annealing collector engine
│   ├── actions/               # State mutation actions
│   │   ├── action.py          # ActionBase ABC
│   │   ├── add_division.py
│   │   ├── add_teams.py
│   │   ├── remove_division.py
│   │   ├── remove_team.py
│   │   ├── swap_division_from_queue.py
│   │   ├── swap_divisions.py
│   │   └── __init__.py        # random_actions_generator
│   ├── conditions/            # Penalty conditions
│   │   ├── condition.py       # ICondition ABC
│   │   ├── group_size.py
│   │   ├── level_difference_condition.py
│   │   ├── player_type_num_difference.py
│   │   ├── team_size_condition.py
│   │   └── __init__.py        # build_conditions
│   ├── rules/                 # Rules state collections
│   │   ├── base_rules_collection.py
│   │   ├── wait_time_rules_collection.py
│   │   ├── rules_collection.py  # IRulesCollection + RulesState
│   │   └── __init__.py
│   ├── group_collector.py     # Main SA loop (GroupCollector)
│   └── __init__.py
├── matchmaker_queue/          # Queue management
│   ├── key/                   # Queue key builders (by level etc.)
│   │   ├── key_builder/
│   │   ├── queue_key_by_level.py
│   │   ├── queue_key_condition.py
│   │   └── __init__.py
│   ├── queue.py               # Division queue (size-buckets + priority)
│   ├── queue_manager.py       # Multi-key queue manager
│   └── __init__.py
├── multiprocess_mathmaker/    # Multiprocessing wrappers
│   ├── group_collector_process.py
│   ├── matcmaker.py           # MatchmakerProcessManager
│   ├── queue_pipe.py          # QueueManagerProxy
│   ├── queue_process.py       # QueueManagerProcess
│   └── __init__.py
├── rules_builder/             # Builder pattern for rules
│   ├── base_rules_builder.py
│   ├── wait_time_rules_builder.py
│   ├── rules_director.py      # Factory selector by type
│   ├── rules_builder.py       # IRulesBuilder ABC
│   └── __init__.py
├── battle_rules.py            # (present but unread)
├── simple_matchmaker.py       # Single-process entry point
├── conftest.py                # Pytest configuration
└── player.py                  # Player namedtuple + PlayerType enum

tests/
├── helper_functions.py        # generate_division utility
├── mm_collect_battle_group_test.py
├── test_queue_process.py
└── perf_tests/
    └── perf.py                # Performance / multiprocess benchmark
```

---

## Core Domain

### Player (`player.py`)

- `PlayerType(IntEnum)`: ALPHA, BETA, GAMMA
- `Player = namedtuple("Player", ["type", "level"])`

### Division (`battle_group/division.py`)

Container for players queuing together.
- Tracks `size`, `max_level`, `enqueue_time`, and per-type counts.
- Mutable via `add_player()`.

### Team (`battle_group/team.py`)

Container for multiple `Division` objects.
- Aggregates `players_types_num`, `size`, `max_level`, `min_enqueue_time`.
- `copy()` provides shallow-copy for immutable BattleGroup operations.

### BattleGroup (`battle_group/battle_group.py`)

Immutable container of `Team`s.
- `wait_time` derived from `min(team.min_enqueue_time)`.
- All mutation methods (`add_division`, `remove_division`, `swap_division`, `extend_size`, `remove_team`) return **new** `BattleGroup` instances (functional updates).
- This supports simulated annealing rollback/accept semantics without side effects.

---

## Algorithm: Simulated Annealing

### Location
`src/collector/group_collector.py` — `GroupCollector.process_battle_groups()`

### Flow

1. **Initialize** empty `BattleGroup`.
2. Compute current `RulesState` (penalty sum of all conditions).
3. Loop:
   a. `__generate_candidate` — picks a random `Action` and applies it to produce a new `BattleGroup`.
   b. Compute `candidate_state.penalty`.
   c. If `penalty == 0` → **COLLECTED** (optimal group found).
   d. If `candidate.penalty < current.penalty` → **accept** (strict improvement).
   e. If `candidate.penalty > current.penalty` → **accept with probability** based on temperature schedule (standard Metropolis criterion):
      - `temperature = candidate.temperature / log(1 + iteration)`
      - `probability = exp(-(delta_penalty) / temperature)`
   f. If rejected → action `on_rejected()` reverts queue side effects.
4. Time budget: `MAX_PROCESS_TIME = 0.7` seconds (single-process) or `1.4` seconds (multi-process).

### Actions (`collector/actions/`)

| Action | Effect | Priority |
|--------|--------|----------|
| `AddTeamsAction` | Extend `BattleGroup` to target team count | Priority |
| `RemoveTeamAction` | Remove an empty/excess team | Priority |
| `AddDivisionAction` | Pop division from queue, add to vacant team | Normal |
| `RemoveDivisionAction` | Remove random division from group (returns to queue) | Normal |
| `SwapDivisionsFromQueueAction` | Remove division, replace with queue pop | Normal |
| `SwapDivisionsAction` | Swap/move divisions between two teams | Normal |

- On **approval**: added divisions stay removed from queue; removed divisions are enqueued back.
- On **rejection**: rollback via `enqueue()` / `enqueue()` to restore queue state.

### Penalty Conditions (`collector/conditions/`)

| Condition | Required Fields | Penalty Logic |
|-----------|-----------------|---------------|
| `GroupSizeCondition` | `teams_num` | `abs(size - teams_num)` |
| `TeamSizeCondition` | `min_team_size`, `max_team_size` | Sum of deficits below `min_team_size` + equalization delta when any team exceeds `min_team_size` |
| `PlayerTypeNumDifferenceCondition` | `player_type_num_diff`, `teams_num` | Per-pair team penalty for player type count differences exceeding threshold |
| `LevelDifferenceCondition` | `max_level_difference`, `teams_num` | Per-division penalty when level spread exceeds threshold |

All penalties are **non-negative integers**. Target is 0.

---

## Queue Architecture

### Queue (`matchmaker_queue/queue.py`)

- Stores divisions in `dict[size] -> sorted list` ordered by `enqueue_time`.
- `pop(size)` picks a random queue bucket fitting the size constraint, then pops from the front slice (`POP_PRIORITY_COEFFICIENT = 0.2`) to bias toward earlier entries without being strictly FIFO.
- `bisect.insort` maintains priority order.

### QueueManager (`matchmaker_queue/queue_manager.py`)

- Holds per-`battle_type` -> per-`queue_key` -> `Queue` hierarchy.
- `pop(battle_type, battle_group, division_size)` filters queues by keys compatible with current group levels, shuffles, and attempts `queue.pop()`.

### Queue Keys (`matchmaker_queue/key/`)

- `ByLevelQueueKeyCondition`: key = `division.max_level`. Available keys derived from group min/max level ± `max_level_difference`.
- `BaseQueueKeyBuilder` / `WaitTimeQueueKeyBuilder` compose key tuples.

---

## Rules Builders

- `BaseRulesBuilder`: single static rule set + `BaseQueueKeyBuilder`.
- `WaitTimeRulesBuilder`: supports time-phased rules (`by_time`). At runtime, `WaitTimeRulesCollection` selects rule set by `bisect(time_intervals, battle_group.wait_time)`.
- `RulesDirector`: factory selecting builder by `rules['type']` (`'base'` or `'by_time'`).

---

## Multiprocessing Mode

### Components

- `MatchmakerProcessManager` (`multiprocess_mathmaker/matcmaker.py`)
  - Spawns `QueueManagerProcess` + N `GroupCollectorProcess` workers.
  - Uses `multiprocessing.Pipe` for queue operations and `mp.Queue` for enqueue/results.
- `QueueManagerProcess` (`queue_process.py`)
  - Runs `QueueManager` in dedicated process.
  - Handles `POP`/`STOP` actions via pipe with `RLock`.
- `GroupCollectorProcess` (`group_collector_process.py`)
  - Each worker independently runs SA loop, publishes `(result, group)` to result queue.

### Entry Points

| Mode | File | Class |
|------|------|-------|
| Single-process | `simple_matchmaker.py` | `SimpleMatchmaker` |
| Multi-process | `multiprocess_mathmaker/matcmaker.py` | `MatchmakerProcessManager` |

---

## Testing

- `tests/mm_collect_battle_group_test.py` — Unit tests for 3-team/3-size perfect matchmaking (type-balanced exact teams).
- `tests/test_queue_process.py` — Smoke test for multiprocessing enqueue/pop via pipe.
- `tests/perf_tests/perf.py` — Benchmark: 4,000 divisions, 4 collector workers, measures success/fail rate.

---

## Observations & Potential Issues

1. **Immutability cost** — `BattleGroup` returns new instances on every mutation. For large groups this may be allocation-heavy under tight `MAX_PROCESS_TIME` loops, though Python GC handles small objects reasonably well.
2. **Temperature schedule** — `temperature / log(1 + iteration)` decays quickly; for fast loops with hundreds/thousands of iterations this can drive acceptance probability to near-zero very rapidly, possibly trapping in local minima before time expires.
3. **Queue `pop` priority bias** — `random.randint(0, int(len(queue) * 0.2))` only picks from the first 20% of each size bucket. This is not strictly FIFO and may starve later entries if early ones are repeatedly popped and rejected.
4. **Dead code / unused** — `RemoveTeamAction.remove_division` typo-like naming in comment? No actual issue. `_on_enqueue` in `QueueManagerProcess` is defined but not wired into `_action_to_func`.
5. **Exception handling** — `GroupCollectorProcess.run()` catches and re-raises exceptions after printing; without restart logic, one crash kills the worker permanently. `SimpleMatchmaker.process()` does not catch `Exception` at all.
6. **Typo in filename** — `multiprocess_mathmaker/matcmaker.py` (missing `ch`).
7. **LevelDifferenceCondition penalty** — penalty increments per violating division, but does not scale by violation magnitude (levels can differ by arbitrary amounts for same `penalty += 1`).
8. **Random seeding** — no explicit seed; results are non-deterministic across runs.
9. **`.env` in VCS** — `.env` is checked into Git but listed in `.gitignore`, indicating it may have been committed before ignore added. Contains only `PYTHONPATH=./src`.

---

## Metrics

| Metric | Count |
|--------|-------|
| Python source files | 38 |
| Test files | 3 |
| Performance test files | 1 |
| Abstract base classes | 6 (`ICondition`, `ActionBase`, `IRulesCollection`, `IRulesBuilder`, `IQueueKeyBuilder`, `IQueueKeyCondition`) |
| Concrete condition implementations | 4 |
| Concrete action implementations | 6 |
| Git commits (visible) | 14 |
