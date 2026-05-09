namespace Matchmaker.RulesBuilder;

using Matchmaker.Conditions;
using Matchmaker.Queue;
using Matchmaker.Rules;

public class WaitTimeRulesBuilder : IRulesBuilder
{
    public IRulesCollection BuildRulesCollection(Dictionary<string, object> rules)
    {
        var commonConditions = (Dictionary<string, object>)rules["common_conditions"];
        var byTime = ((Dictionary<double, Dictionary<string, object>>)rules["by_time"])
            .OrderBy(kv => kv.Key)
            .ToList();

        var timeIntervals = new List<double>();
        var rulesCollections = new List<IRulesCollection>();
        foreach (var (t, timeRules) in byTime)
        {
            var fullRules = new Dictionary<string, object>(commonConditions);
            foreach (var kv in timeRules)
                fullRules[kv.Key] = kv.Value;
            timeIntervals.Add(t);
            var conditions = ConditionsBuilder.Build(fullRules);
            double initialTemperature = Convert.ToDouble(fullRules["initial_temperature"]);
            rulesCollections.Add(new BaseRulesCollection(fullRules, initialTemperature, conditions));
        }
        return new WaitTimeRulesCollection(timeIntervals, rulesCollections);
    }

    public IQueueKeyBuilder BuildQueueKeyBuilder(Dictionary<string, object> rules)
    {
        var commonConditions = (Dictionary<string, object>)rules["common_conditions"];
        var byTime = ((Dictionary<double, Dictionary<string, object>>)rules["by_time"])
            .OrderBy(kv => kv.Key)
            .ToList();

        var timeIntervals = new List<double>();
        var timeBuilders = new List<IQueueKeyBuilder>();
        foreach (var (t, timeRules) in byTime)
        {
            var fullRules = new Dictionary<string, object>(commonConditions);
            foreach (var kv in timeRules)
                fullRules[kv.Key] = kv.Value;
            timeIntervals.Add(t);
            var conditions = QueueKeyConditionsBuilder.Build(fullRules);
            timeBuilders.Add(new BaseQueueKeyBuilder(conditions));
        }
        return new WaitTimeQueueKeyBuilder(timeIntervals, timeBuilders);
    }
}
