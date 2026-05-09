namespace Matchmaker.Actions;

using Matchmaker.Domain;
using Matchmaker.Queue;

public class RemoveDivisionAction : ActionBase
{
    private Division? _removedDivision;

    public override BattleGroup? Execute(double currentTime, QueueManager queue, string battleType, BattleGroup battleGroup, Random random)
    {
        if (battleGroup.IsEmpty())
            return null;

        var notEmptyTeams = battleGroup.Teams
            .Select((team, i) => (i, team))
            .Where(t => t.team.Size > 0)
            .ToList();
        if (notEmptyTeams.Count == 0)
            return null;

        var (teamId, team) = notEmptyTeams[random.Next(notEmptyTeams.Count)];
        var division = team.Divisions[random.Next(team.Divisions.Count)];

        var newBattleGroup = battleGroup.RemoveDivision(currentTime, teamId, division);
        _removedDivision = division;
        return newBattleGroup;
    }

    public override void OnApproved(QueueManager queue, string battleType)
    {
        if (_removedDivision != null)
        {
            queue.Enqueue(battleType, _removedDivision);
            _removedDivision = null;
        }
    }

    public override void OnRejected(QueueManager queue, string battleType)
    {
        _removedDivision = null;
    }
}
