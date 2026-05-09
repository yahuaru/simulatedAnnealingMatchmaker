namespace Matchmaker.Conditions;

using Matchmaker.Domain;

public class PlayerTypeNumDifferenceCondition(Dictionary<string, object> rules) : ICondition
{
    private readonly Dictionary<PlayerType, int> _playerTypeNumDiff = (Dictionary<PlayerType, int>)rules["player_type_num_diff"];
    private readonly int _teamsNum = (int)rules["teams_num"];

    public int Check(BattleGroup battleGroup)
    {
        int penaltyPerTeam = _playerTypeNumDiff.Values.Sum();
        if (battleGroup.IsEmpty())
        {
            penaltyPerTeam = _playerTypeNumDiff.Count;
            return _teamsNum * (_teamsNum - 1) / 2 * penaltyPerTeam;
        }

        int penalty = 0;
        var teams = battleGroup.Teams;
        for (int i = 0; i < teams.Count - 1; i++)
        {
            var team = teams[i];
            if (team.Size > 0)
            {
                for (int j = i + 1; j < teams.Count; j++)
                {
                    var otherTeam = teams[j];
                    foreach (PlayerType playerType in Enum.GetValues(typeof(PlayerType)))
                    {
                        int typeNum = team.PlayersTypesNum[playerType];
                        int otherTypeNum = otherTeam.PlayersTypesNum[playerType];
                        int delta = Math.Abs(typeNum - otherTypeNum);
                        int allowedDiff = _playerTypeNumDiff[playerType];
                        if (delta > allowedDiff)
                            penalty += delta - allowedDiff;
                    }
                }
            }
            else
            {
                penalty += (_teamsNum - i - 1) * penaltyPerTeam;
            }
        }
        return penalty;
    }
}
