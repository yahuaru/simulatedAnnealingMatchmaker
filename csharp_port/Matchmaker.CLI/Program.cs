using Matchmaker.Domain;
using Matchmaker.Utils;

const int TeamsNum = 3;
const int TeamSize = 3;

var rules = new Dictionary<string, object>
{
    ["type"] = "base",
    ["teams_num"] = TeamsNum,
    ["min_team_size"] = TeamSize,
    ["max_team_size"] = TeamSize,
    ["player_type_num_diff"] = new Dictionary<PlayerType, int>
    {
        [PlayerType.Alpha] = 0,
        [PlayerType.Beta] = 0,
        [PlayerType.Gamma] = 0,
    },
};

foreach (var arg in args)
{
    var parts = arg.Split('=', 2);
    if (parts.Length == 2)
    {
        rules[parts[0]] = ParseValue(parts[1]);
    }
}

if (!rules.ContainsKey("initial_temperature"))
    rules["initial_temperature"] = 1.0;

if (args.Contains("--estimate-temperature"))
{
    int sampleCount = 50;
    double targetProb = 0.8;
    for (int i = 0; i < args.Length - 1; i++)
    {
        if (args[i] == "--samples" && int.TryParse(args[i + 1], out var sc))
            sampleCount = sc;
        if (args[i] == "--target-probability" && double.TryParse(args[i + 1], out var tp))
            targetProb = tp;
    }

    var random = new Random(42);
    bool verbose = args.Contains("--verbose");
    double t0 = TemperatureEstimator.EstimateForRules(rules, random: random, sampleCount: sampleCount, targetAcceptanceProbability: targetProb, verbose: verbose);
    Console.WriteLine($"Estimated initial temperature: {t0:F4}");
    Console.WriteLine($"  samples: {sampleCount}");
    Console.WriteLine($"  target acceptance probability: {targetProb}");
    return;
}

Console.WriteLine("Usage:");
Console.WriteLine("  dotnet run -- --estimate-temperature [--samples N] [--target-probability P]");
Console.WriteLine("  dotnet run -- --estimate-temperature teams_num=4 min_team_size=3 max_team_size=3");

static object ParseValue(string s)
{
    if (int.TryParse(s, out var i)) return i;
    if (double.TryParse(s, out var d)) return d;
    return s;
}
