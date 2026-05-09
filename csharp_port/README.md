# SimulatedAnnealingMatchmaker (C# Port)

Single-threaded C# port of the Python matchmaking system using **Simulated Annealing** to compose balanced battle groups from a queue of player divisions.

## Build

Requires .NET SDK 10+.

```bash
cd csharp_port
dotnet build
```

Run tests:

```bash
dotnet run --project Matchmaker.Tests/Matchmaker.Tests.csproj
```

## Configuration

Rules are defined in a YAML file. See `rules.yaml` for examples.

```yaml
test_battle_group:
  type: base
  teams_num: 3
  min_team_size: 3
  max_team_size: 3
  player_type_num_diff:
    alpha: 0
    beta: 0
    gamma: 0
  initial_temperature: 3

4v4_battle:
  type: base
  teams_num: 2
  min_team_size: 4
  max_team_size: 4
  player_type_num_diff:
    alpha: 1
    beta: 1
    gamma: 1
  initial_temperature: 4
  by_level:
    max_level_difference: 2
    min_level: 1
    max_level: 10

timed_match:
  type: by_time
  teams_num: 3
  min_team_size: 3
  max_team_size: 3
  common_conditions:
    player_type_num_diff:
      alpha: 1
      beta: 1
      gamma: 1
    by_level:
      max_level_difference: 2
      min_level: 1
      max_level: 10
  by_time:
    "0.0":
      initial_temperature: 4
      max_level_difference: 1
    "30.0":
      initial_temperature: 6
      max_level_difference: 3
    "60.0":
      initial_temperature: 8
      max_level_difference: 5
```

### Rule fields

| Field | Type | Description |
|-------|------|-------------|
| `type` | string | `base` or `by_time` |
| `teams_num` | int | Number of teams in a battle group |
| `min_team_size` | int | Minimum players per team |
| `max_team_size` | int | Maximum players per team |
| `player_type_num_diff` | map | Max allowed difference per `PlayerType` (alpha/beta/gamma) between teams |
| `initial_temperature` | double | Starting SA temperature (can be auto-estimated) |
| `by_level` | map | `max_level_difference`, `min_level`, `max_level` for level-based queue keys |
| `common_conditions` | map | (for `by_time`) shared across all time intervals |
| `by_time` | map | Time interval overrides keyed by wait-time seconds |

## CLI

The CLI is provided by `Matchmaker.CLI`.

### Global options

| Option | Description |
|--------|-------------|
| `--rules <path>` | Path to YAML rules file (default: `rules.yaml`) |
| `key=value` | Override any rule field for all battle types (e.g. `teams_num=4`) |

### Commands

#### `--estimate-temperature`

Runs **Algorithm 1** to estimate the optimal initial SA temperature by sampling random walks and computing the average positive penalty delta.

| Option | Default | Description |
|--------|---------|-------------|
| `--all` | false | Estimate for every battle type in the rules file |
| `--samples N` | 50 | Number of random walk steps to sample |
| `--target-probability P` | 0.8 | Target Metropolis acceptance probability |
| `--seed-queue-size S` | 500 | Synthetic divisions to seed the queue |
| `--verbose` | false | Print the random walk step-by-step |

**Examples:**

```bash
# Estimate for first battle type
dotnet run --project Matchmaker.CLI -- --rules rules.yaml --estimate-temperature

# Estimate all battle types
dotnet run --project Matchmaker.CLI -- --rules rules.yaml --estimate-temperature --all

# Verbose single walk
dotnet run --project Matchmaker.CLI -- --rules rules.yaml --estimate-temperature --verbose

# More samples, higher acceptance target
dotnet run --project Matchmaker.CLI -- --rules rules.yaml --estimate-temperature --samples 100 --target-probability 0.9

# Override a rule inline and estimate
dotnet run --project Matchmaker.CLI -- --rules rules.yaml --estimate-temperature teams_num=4 max_team_size=3
```

**Sample output:**

```
[test_battle_group] Estimated initial temperature: 21.2867
  samples: 50
  target acceptance probability: 0.8
  seed queue size: 500
[4v4_battle] Estimated initial temperature: 7.4690
  samples: 50
  target acceptance probability: 0.8
  seed queue size: 500
[timed_match] Estimated initial temperature: 17.9257
  samples: 50
  target acceptance probability: 0.8
  seed queue size: 500
```

#### `--match` (or `-m`)

Runs the matchmaker once after enqueuing synthetic test divisions.

**Example:**

```bash
dotnet run --project Matchmaker.CLI -- --rules rules.yaml --match
```

## Project Structure

```
csharp_port/
├── Matchmaker/
│   ├── Config/RulesConfigLoader.cs    # YAML parsing
│   ├── Domain/                        # Player, Division, Team, BattleGroup
│   ├── Conditions/                    # Penalty conditions
│   ├── Actions/                       # SA mutation actions
│   ├── Collector/                     # GroupCollector (simulated annealing loop)
│   ├── Queue/                         # Queue, QueueManager, key builders
│   ├── Rules/                         # RulesState, IRulesCollection
│   ├── RulesBuilder/                  # Builder + Director pattern
│   ├── Utils/TemperatureEstimator.cs  # Algorithm 1 temperature estimation
│   └── Matchmaker.csproj
├── Matchmaker.CLI/
│   └── Program.cs                     # CLI entry point
├── Matchmaker.Tests/
│   └── Program.cs                     # Console test runner
└── rules.yaml                         # Example configuration
```

## Algorithm

The core optimization is **Simulated Annealing** with a penalty function:

1. Start with an empty `BattleGroup`
2. Apply random actions (`add/remove/swap` divisions) to generate candidates
3. Accept strict improvements always; accept worse candidates with probability `exp(-Δ/T)`
4. Temperature decays as `T = T0 / log(1 + iteration)`
5. Stop when penalty reaches 0 or time budget expires

### Initial Temperature Estimation (Algorithm 1)

Instead of guessing `T0`, the CLI can estimate it automatically:

1. Seed the queue with random synthetic divisions
2. Start from a representative state (empty group extended to `teams_num`)
3. Walk `N` random steps, always accepting, recording positive penalty deltas
4. Compute average positive delta `Δ̄`
5. Solve for temperature: `T0 = -Δ̄ / ln(p_target)`

This auto-scales to whatever rules and conditions are configured.
