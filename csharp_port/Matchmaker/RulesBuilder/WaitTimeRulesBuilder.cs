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

        // Collect root-level fields that aren't structural
        var rootFields = new Dictionary<string, object>();
        foreach (var kv in rules)
        {
            if (kv.Key is "type" or "common_conditions" or "by_time")
                continue;
            rootFields[kv.Key] = kv.Value;
        }

        var timeIntervals = new List<double>();
        var rulesCollections = new List<IRulesCollection>();
        foreach (var (t, timeRules) in byTime)
        {
            var fullRules = new Dictionary<string, object>(rootFields);
            foreach (var kv in commonConditions)
                fullRules[kv.Key] = kv.Value;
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

        var rootFields = new Dictionary<string, object>();
        foreach (var kv in rules)
        {
            if (kv.Key is "type" or "common_conditions" or "by_time")
                continue;
            rootFields[kv.Key] = kv.Value;
        }

        var timeIntervals = new List<double>();
        var timeBuilders = new List<IQueueKeyBuilder>();
        foreach (var (t, timeRules) in byTime)
        {
            var fullRules = new Dictionary<string, object>(rootFields);
            foreach (var kv in commonConditions)
                fullRules[kv.Key] = kv.Value;
            foreach (var kv in timeRules)
                fullRules[kv.Key] = kv.Value;
            timeIntervals.Add(t);
            var conditions = QueueKeyConditionsBuilder.Build(fullRules);
            timeBuilders.Add(new BaseQueueKeyBuilder(conditions));
        }
        return new WaitTimeQueueKeyBuilder(timeIntervals, timeBuilders);
    }
}
