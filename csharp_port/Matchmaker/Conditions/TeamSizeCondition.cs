namespace Matchmaker.Conditions;

using Matchmaker.Domain;

public class TeamSizeCondition(Dictionary<string, object> rules) : ICondition
{
    private readonly int _teamsNum = (int)rules["teams_num"];
    private readonly int _minTeamSize = (int)rules["min_team_size"];
    private readonly int _maxTeamSize = (int)rules["max_team_size"];
    private readonly bool _teamSizeEqual = rules.TryGetValue("team_size_equal", out var val) && val is bool b ? b : true;

    public int Check(BattleGroup battleGroup)
    {
        if (battleGroup.IsEmpty())
            return _teamsNum * _minTeamSize;

        int maxTeamSize = battleGroup.Teams.Max(t => t.Size);
        int penalty = 0;
        foreach (var team in battleGroup.Teams)
        {
            if (maxTeamSize >= _minTeamSize && _teamSizeEqual)
                penalty += Math.Abs(maxTeamSize - team.Size);
            else
                penalty += Math.Max(_minTeamSize - team.Size, 0);
        }
        return penalty;
    }
}
