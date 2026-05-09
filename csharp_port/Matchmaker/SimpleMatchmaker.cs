namespace Matchmaker;

using System.Diagnostics;
using Matchmaker.Collector;
using Matchmaker.Domain;
using Matchmaker.Queue;
using Matchmaker.Rules;
using Matchmaker.RulesBuilder;

public class SimpleMatchmaker
{
    private readonly List<string> _availableBattleTypes = new();
    private readonly Dictionary<string, IRulesCollection> _rulesCollectors = new();
    private readonly Dictionary<string, IQueueKeyBuilder> _queueKeyBuilders = new();
    private readonly QueueManager _queueManager;
    private readonly Random _random;

    public const double MaxProcessTime = 0.7;

    public SimpleMatchmaker(Dictionary<string, Dictionary<string, object>> rules, Random? random = null)
    {
        _random = random ?? new Random();
        foreach (var kv in rules)
        {
            var battleType = kv.Key;
            var rulesDict = kv.Value;
            _availableBattleTypes.Add(battleType);
            _rulesCollectors[battleType] = RulesDirector.BuildRulesCollector(rulesDict);
            _queueKeyBuilders[battleType] = RulesDirector.BuildQueueKeyBuilder(rulesDict);
        }
        _queueManager = new QueueManager(_queueKeyBuilders);
    }

    public BattleGroup? Process()
    {
        var battleType = _availableBattleTypes[_random.Next(_availableBattleTypes.Count)];
        var collector = new GroupCollector(_queueManager, battleType, _rulesCollectors[battleType], _random);

        double currentTime = UnixTimeSeconds();
        var stopwatch = Stopwatch.StartNew();
        var (result, group) = collector.ProcessBattleGroups(currentTime);
        while (result == ProcessResult.NotCollected && stopwatch.Elapsed.TotalSeconds < MaxProcessTime)
        {
            (result, group) = collector.ProcessBattleGroups(currentTime);
        }

        if (result != ProcessResult.Collected)
            collector.Cleanup();

        return group;
    }

    public void EnqueueDivision(string battleType, Division division)
    {
        _queueManager.Enqueue(battleType, division);
    }

    public void DequeueDivision(string battleType, Division division)
    {
        _queueManager.Dequeue(battleType, division);
    }

    private static double UnixTimeSeconds()
        => (DateTimeOffset.UtcNow - DateTimeOffset.UnixEpoch).TotalSeconds;
}
