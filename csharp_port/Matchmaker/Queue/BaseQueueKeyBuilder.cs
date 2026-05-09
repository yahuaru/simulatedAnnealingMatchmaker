namespace Matchmaker.Queue;

using Matchmaker.Domain;

public class BaseQueueKeyBuilder(List<IQueueKeyCondition> keyBuilders) : IQueueKeyBuilder
{
    public QueueKey GetDivisionKey(Division division)
    {
        var values = new List<object>();
        foreach (var builder in keyBuilders)
            values.Add(builder.GetKey(division));
        return new QueueKey(values);
    }

    public List<List<object>> GetAvailableKeys(BattleGroup battleGroup)
    {
        var descriptions = new List<List<object>>();
        foreach (var builder in keyBuilders)
            descriptions.Add(builder.GetAvailableKeys(battleGroup));
        return descriptions;
    }
}
