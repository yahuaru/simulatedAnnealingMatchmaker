namespace Matchmaker.Actions;

using Matchmaker.Domain;
using Matchmaker.Queue;

public class AddDivisionAction(Dictionary<string, object> rules) : ActionBase
{
    private readonly int _maxTeamSize = (int)rules["max_team_size"];
    private Division? _addedDivision;

    public override BattleGroup? Execute(double currentTime, QueueManager queue, string battleType, BattleGroup battleGroup, Random random)
    {
        var vacantTeams = battleGroup.Teams
            .Select((team, i) => (i, team))
            .Where(t => t.team.Size < _maxTeamSize)
            .ToList();
        if (vacantTeams.Count == 0)
            return null;

        var (teamId, vacantTeam) = vacantTeams[random.Next(vacantTeams.Count)];
        var divisionFromQueue = queue.Pop(battleType, battleGroup, _maxTeamSize - vacantTeam.Size, random);
        if (divisionFromQueue is null)
            return null;

        var newBattleGroup = battleGroup.AddDivision(currentTime, teamId, divisionFromQueue);
        _addedDivision = divisionFromQueue;
        return newBattleGroup;
    }

    public override void OnApproved(QueueManager queue, string battleType)
    {
        _addedDivision = null;
    }

    public override void OnRejected(QueueManager queue, string battleType)
    {
        if (_addedDivision != null)
        {
            queue.Enqueue(battleType, _addedDivision);
            _addedDivision = null;
        }
    }
}
