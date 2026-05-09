namespace Matchmaker.RulesBuilder;

using Matchmaker.Conditions;
using Matchmaker.Queue;
using Matchmaker.Rules;

public class BaseRulesBuilder : IRulesBuilder
{
    public IRulesCollection BuildRulesCollection(Dictionary<string, object> rules)
    {
        var conditions = ConditionsBuilder.Build(rules);
        double initialTemperature = Convert.ToDouble(rules["initial_temperature"]);
        return new BaseRulesCollection(rules, initialTemperature, conditions);
    }

    public IQueueKeyBuilder BuildQueueKeyBuilder(Dictionary<string, object> rules)
    {
        var queueKeyConditions = QueueKeyConditionsBuilder.Build(rules);
        return new BaseQueueKeyBuilder(queueKeyConditions);
    }
}
