namespace Matchmaker.Queue;

public static class QueueKeyConditionsBuilder
{
    public static List<IQueueKeyCondition> Build(Dictionary<string, object> rules)
    {
        var builders = new List<IQueueKeyCondition>();
        if (rules.ContainsKey("by_level"))
            builders.Add(new ByLevelQueueKeyCondition(rules));
        return builders;
    }
}
