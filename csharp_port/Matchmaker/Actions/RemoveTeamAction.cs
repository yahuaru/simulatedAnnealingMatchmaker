namespace Matchmaker.Actions;

using Matchmaker.Domain;
using Matchmaker.Queue;

public class RemoveTeamAction(Dictionary<string, object> rules) : ActionBase
{
    private readonly int _teamsNum = (int)rules["teams_num"];

    public override BattleGroup? Execute(double currentTime, QueueManager queue, string battleType, BattleGroup battleGroup, Random random)
    {
        if (battleGroup.Size() <= _teamsNum)
            return null;

        for (int teamId = 0; teamId < battleGroup.Teams.Count; teamId++)
        {
            if (battleGroup.Teams[teamId].Size == 0)
                return battleGroup.RemoveTeam(currentTime, teamId);
        }

        return battleGroup.RemoveTeam(currentTime, random.Next(battleGroup.Teams.Count));
    }
}
