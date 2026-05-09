namespace Matchmaker.Queue;

using Matchmaker.Domain;

public class ByLevelQueueKeyCondition : IQueueKeyCondition
{
    private readonly int _maxLevelDifference;
    private readonly int _minLevel;
    private readonly int _maxLevel;

    public ByLevelQueueKeyCondition(Dictionary<string, object> rules)
    {
        Dictionary<string, object> source;
        if (rules.TryGetValue("common_conditions", out var cc) && cc is Dictionary<string, object> common)
            source = common;
        else
            source = rules;

        var byLevel = (Dictionary<string, object>)source["by_level"];
        _maxLevelDifference = (int)byLevel["max_level_difference"];
        _minLevel = (int)byLevel["min_level"];
        _maxLevel = (int)byLevel["max_level"];
    }

    public object GetKey(Division division) => division.MaxLevel;

    public List<object> GetAvailableKeys(BattleGroup battleGroup)
    {
        if (battleGroup.IsEmpty())
        {
            var fullRange = new List<object>();
            for (int i = _minLevel; i <= _maxLevel; i++) fullRange.Add(i);
            return fullRange;
        }

        int maxLevel = 0;
        int minLevel = int.MaxValue;
        foreach (var team in battleGroup.Teams)
            foreach (var division in team.Divisions)
            {
                maxLevel = Math.Max(division.MaxLevel, maxLevel);
                minLevel = Math.Min(division.MaxLevel, minLevel);
            }

        int maxLevelKey = Math.Min(minLevel + _maxLevelDifference, _maxLevel);
        int minLevelKey = Math.Max(maxLevel - _maxLevelDifference, _minLevel);
        var range = new List<object>();
        for (int i = minLevelKey; i <= maxLevelKey; i++) range.Add(i);
        return range;
    }
}
