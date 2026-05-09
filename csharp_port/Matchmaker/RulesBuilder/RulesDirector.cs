namespace Matchmaker.RulesBuilder;

using Matchmaker.Queue;
using Matchmaker.Rules;

public static class RulesDirector
{
    private static readonly Dictionary<string, IRulesBuilder> TypeToCollection = new()
    {
        ["base"] = new BaseRulesBuilder(),
        ["by_time"] = new WaitTimeRulesBuilder(),
    };

    public static IRulesCollection BuildRulesCollector(Dictionary<string, object> rules)
    {
        var rulesType = (string)rules["type"];
        return TypeToCollection[rulesType].BuildRulesCollection(rules);
    }

    public static IQueueKeyBuilder BuildQueueKeyBuilder(Dictionary<string, object> rules)
    {
        var rulesType = (string)rules["type"];
        return TypeToCollection[rulesType].BuildQueueKeyBuilder(rules);
    }
}
