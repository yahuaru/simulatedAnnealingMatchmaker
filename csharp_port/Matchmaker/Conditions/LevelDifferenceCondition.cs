namespace Matchmaker.Conditions;

using Matchmaker.Domain;

public class LevelDifferenceCondition(Dictionary<string, object> rules) : ICondition
{
    private readonly int _maxLevelDifference = (int)rules["max_level_difference"];
    private readonly int _teamsNum = (int)rules["teams_num"];

    public int Check(BattleGroup battleGroup)
    {
        var levels = new List<int>();
        foreach (var team in battleGroup.Teams)
            foreach (var division in team.Divisions)
                levels.Add(division.MaxLevel);

        if (levels.Count == 0)
            return _maxLevelDifference * _teamsNum;

        int maxLevel = levels.Max();
        int penalty = 0;
        foreach (int level in levels)
            if (Math.Abs(level - maxLevel) > _maxLevelDifference)
                penalty += 1;

        return penalty;
    }
}
