namespace Matchmaker.Conditions;

using Matchmaker.Domain;

public class GroupSizeCondition(Dictionary<string, object> rules) : ICondition
{
    private readonly int _teamsNum = (int)rules["teams_num"];

    public int Check(BattleGroup battleGroup)
    {
        return Math.Abs(battleGroup.Size() - _teamsNum);
    }
}
