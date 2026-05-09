using Matchmaker;
using Matchmaker.Config;
using Matchmaker.Domain;
using Matchmaker.Utils;

string rulesPath = "rules.yaml";
string? targetBattleType = null;

for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--rules" && i + 1 < args.Length)
    {
        rulesPath = args[i + 1];
    }
}

if (!File.Exists(rulesPath))
{
    Console.WriteLine($"Rules file not found: {rulesPath}");
    return 1;
}

Dictionary<string, Dictionary<string, object>> rules;
try
{
    rules = RulesConfigLoader.LoadFromFile(rulesPath);
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to load rules: {ex.Message}");
    return 1;
}

// Handle named overrides from CLI: key=value
for (int i = 0; i < args.Length; i++)
{
    if (args[i].StartsWith("--")) continue;
    var parts = args[i].Split('=', 2);
    if (parts.Length == 2)
    {
        foreach (var (_, battleRules) in rules)
            battleRules[parts[0]] = RulesConfigLoader.ParseScalar(parts[1]);
    }
}

if (rules.Count == 0)
{
    Console.WriteLine("No battle types defined in rules file.");
    return 1;
}

// Pick first battle type for targeted CLI ops unless --all is passed
if (!args.Contains("--all"))
    targetBattleType = rules.Keys.First();

if (args.Contains("--estimate-temperature"))
{
    int sampleCount = 50;
    double targetProb = 0.8;
    int seedQueueSize = 500;
    bool verbose = args.Contains("--verbose");

    for (int i = 0; i < args.Length - 1; i++)
    {
        if (args[i] == "--samples" && int.TryParse(args[i + 1], out var sc))
            sampleCount = sc;
        if (args[i] == "--target-probability" && double.TryParse(args[i + 1], out var tp))
            targetProb = tp;
        if (args[i] == "--seed-queue-size" && int.TryParse(args[i + 1], out var sqs))
            seedQueueSize = sqs;
    }

    var random = new Random(42);
    var typesToEstimate = args.Contains("--all") ? rules.Keys.ToList() : new List<string> { targetBattleType! };

    foreach (var battleType in typesToEstimate)
    {
        double t0 = TemperatureEstimator.EstimateForRules(
            rules[battleType],
            battleType: battleType,
            random: random,
            sampleCount: sampleCount,
            targetAcceptanceProbability: targetProb,
            seedQueueSize: seedQueueSize,
            verbose: verbose);

        Console.WriteLine($"[{battleType}] Estimated initial temperature: {t0:F4}");
        Console.WriteLine($"  samples: {sampleCount}");
        Console.WriteLine($"  target acceptance probability: {targetProb}");
        Console.WriteLine($"  seed queue size: {seedQueueSize}");
    }
    return 0;
}

if (args.Contains("--match") || args.Contains("-m"))
{
    var random = new Random(42);
    var mm = new SimpleMatchmaker(rules, random);

    // Enqueue some test divisions
    int divisionsToQueue = 50;
    for (int i = 0; i < divisionsToQueue; i++)
    {
        foreach (var battleType in rules.Keys)
        {
            var player = new Player((PlayerType)random.Next(3), random.Next(1, 11));
            var div = new Division(i * 1000 + i, new List<Player> { player }, 0.0);
            mm.EnqueueDivision(battleType, div);
        }
    }

    var group = mm.Process();
    if (group is not null)
    {
        Console.WriteLine("Collected battle group:");
        Console.WriteLine(group);
    }
    else
    {
        Console.WriteLine("No battle group collected.");
    }
    return 0;
}

PrintUsage();
return 0;

static void PrintUsage()
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run -- --rules <path> --estimate-temperature [--all] [--samples N] [--target-probability P] [--seed-queue-size S] [--verbose]");
    Console.WriteLine("  dotnet run -- --rules <path> --match [-m]");
    Console.WriteLine("  dotnet run -- --rules rules.yaml --estimate-temperature --all");
    Console.WriteLine("  dotnet run -- --rules rules.yaml --estimate-temperature teams_num=4");
}
