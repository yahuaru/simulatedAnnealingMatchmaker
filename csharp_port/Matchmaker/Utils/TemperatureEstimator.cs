namespace Matchmaker.Utils;

using Matchmaker.Actions;
using Matchmaker.Domain;
using Matchmaker.Queue;
using Matchmaker.Rules;
using Matchmaker.RulesBuilder;

public class TemperatureEstimator
{
    private readonly QueueManager _queue;
    private readonly IRulesCollection _rulesCollection;
    private readonly Random _random;
    private readonly int _sampleCount;
    private readonly double _targetAcceptanceProbability;

    public TemperatureEstimator(
        QueueManager queue,
        IRulesCollection rulesCollection,
        Random? random = null,
        int sampleCount = 50,
        double targetAcceptanceProbability = 0.8)
    {
        _queue = queue;
        _rulesCollection = rulesCollection;
        _random = random ?? new Random();
        _sampleCount = sampleCount;
        _targetAcceptanceProbability = targetAcceptanceProbability;
    }

    public double Estimate(string battleType, double currentTime, Dictionary<string, object> rules, bool verbose = false)
    {
        var group = new BattleGroup();
        var state = _rulesCollection.GetState(group);
        var positiveDeltas = new List<int>();

        // Warmup: add empty teams so AddDivision actions become viable
        if (state.Rules.TryGetValue("teams_num", out var tn) && tn is int teamsNum)
        {
            var warmup = new AddTeamsAction(state.Rules).Execute(currentTime, _queue, battleType, group, _random);
            if (warmup is not null)
            {
                group = warmup;
                state = _rulesCollection.GetState(group);
            }
        }

        var prototypes = RandomActionsGenerator.Generate(state.Rules, _random).ToList();

        if (verbose)
            Console.WriteLine($"Initial penalty: {state.Penalty}");

        for (int i = 0; i < _sampleCount; i++)
        {
            ActionBase? action = null;
            BattleGroup? candidate = null;

            // Shuffle prototypes and attempt until one succeeds
            var shuffled = prototypes.OrderBy(_ => _random.Next()).ToList();
            foreach (var proto in shuffled)
            {
                action = CloneAction(proto, state.Rules);
                candidate = action.Execute(currentTime, _queue, battleType, group, _random);
                if (candidate is not null) break;
            }

            if (action is null || candidate is null)
                continue;

            var candidateState = _rulesCollection.GetState(candidate);
            int delta = candidateState.Penalty - state.Penalty;

            if (verbose)
                Console.WriteLine($"  step {i + 1}: penalty {state.Penalty} -> {candidateState.Penalty} (delta={delta})");

            if (delta > 0)
                positiveDeltas.Add(delta);

            // Always accept so the random walk explores varied states
            action.OnApproved(_queue, battleType);
            group = candidate;
            state = candidateState;
        }

        if (verbose)
            Console.WriteLine($"Positive deltas collected: {positiveDeltas.Count}");

        if (positiveDeltas.Count == 0)
            return 1.0;

        double avgDelta = positiveDeltas.Average();
        double t0 = -avgDelta / Math.Log(_targetAcceptanceProbability);
        return Math.Max(t0, 0.01);
    }

    private static ActionBase CloneAction(ActionBase proto, Dictionary<string, object> rules)
    {
        return proto switch
        {
            AddTeamsAction => new AddTeamsAction(rules),
            RemoveTeamAction => new RemoveTeamAction(rules),
            AddDivisionAction => new AddDivisionAction(rules),
            RemoveDivisionAction => new RemoveDivisionAction(),
            SwapDivisionsFromQueueAction => new SwapDivisionsFromQueueAction(rules),
            SwapDivisionsAction => new SwapDivisionsAction(rules),
            _ => throw new InvalidOperationException($"Unknown action type: {proto.GetType().Name}")
        };
    }

    public static double EstimateForRules(
        Dictionary<string, object> rules,
        string battleType = "estimation",
        Random? random = null,
        int sampleCount = 50,
        double targetAcceptanceProbability = 0.8,
        int seedQueueSize = 500,
        bool verbose = false)
    {
        // initial_temperature is required by BaseRulesBuilder but we're computing it,
        // so inject a placeholder
        var estimationRules = new Dictionary<string, object>(rules);
        if (!estimationRules.ContainsKey("initial_temperature"))
            estimationRules["initial_temperature"] = 1.0;

        var rulesCollection = RulesDirector.BuildRulesCollector(estimationRules);
        var queueKeyBuilder = RulesDirector.BuildQueueKeyBuilder(estimationRules);
        var queueManager = new QueueManager(new Dictionary<string, IQueueKeyBuilder> { [battleType] = queueKeyBuilder });
        var estimator = new TemperatureEstimator(queueManager, rulesCollection, random, sampleCount, targetAcceptanceProbability);

        double currentTime = (DateTimeOffset.UtcNow - DateTimeOffset.UnixEpoch).TotalSeconds;
        estimator.SeedQueue(battleType, currentTime, seedQueueSize, estimationRules);
        return estimator.Estimate(battleType, currentTime, estimationRules, verbose);
    }

    private void SeedQueue(string battleType, double currentTime, int count, Dictionary<string, object> rules)
    {
        int maxTeamSize = (int)rules["max_team_size"];
        int minLevel = 1;
        int maxLevel = 10;

        if (rules.TryGetValue("by_level", out var blObj) && blObj is Dictionary<string, object> byLevel)
        {
            if (byLevel.TryGetValue("min_level", out var ml) && ml is int mli) minLevel = mli;
            if (byLevel.TryGetValue("max_level", out var mxl) && mxl is int mxli) maxLevel = mxli;
        }

        for (int i = 0; i < count; i++)
        {
            int size = _random.Next(1, maxTeamSize + 1);
            var players = new List<Player>();
            for (int j = 0; j < size; j++)
            {
                var pt = (PlayerType)_random.Next(0, 3);
                int level = _random.Next(minLevel, maxLevel + 1);
                players.Add(new Player(pt, level));
            }
            var division = new Division(i, players, currentTime);
            _queue.Enqueue(battleType, division);
        }
    }
}
