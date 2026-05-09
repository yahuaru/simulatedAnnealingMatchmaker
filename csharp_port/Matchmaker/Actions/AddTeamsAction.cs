namespace Matchmaker.Actions;

using Matchmaker.Domain;
using Matchmaker.Queue;

public class AddTeamsAction(Dictionary<string, object> rules) : ActionBase
{
    private readonly int _teamsNum = (int)rules["teams_num"];

    public override BattleGroup? Execute(double currentTime, QueueManager queue, string battleType, BattleGroup battleGroup, Random random)
    {
        if (battleGroup.Size() >= _teamsNum)
            return null;
        return battleGroup.ExtendSize(currentTime, _teamsNum);
    }
}
