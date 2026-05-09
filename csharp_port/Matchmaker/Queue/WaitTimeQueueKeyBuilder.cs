namespace Matchmaker.Queue;

using Matchmaker.Domain;

public class WaitTimeQueueKeyBuilder(List<double> timeIntervals, List<IQueueKeyBuilder> keyBuilders) : IQueueKeyBuilder
{
    private readonly List<double> _timeIntervals = timeIntervals;

    public QueueKey GetDivisionKey(Division division)
    {
        var values = new List<object>();
        foreach (var builder in keyBuilders)
            values.AddRange(builder.GetDivisionKey(division).Values);
        return new QueueKey(values);
    }

    public List<List<object>> GetAvailableKeys(BattleGroup battleGroup)
    {
        var descriptions = new List<List<object>>();
        foreach (var builder in keyBuilders)
            descriptions.AddRange(builder.GetAvailableKeys(battleGroup));
        return descriptions;
    }
}
