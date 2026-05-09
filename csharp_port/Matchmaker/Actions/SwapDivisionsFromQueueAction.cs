namespace Matchmaker.Actions;

using Matchmaker.Domain;
using Matchmaker.Queue;

public class SwapDivisionsFromQueueAction(Dictionary<string, object> rules) : ActionBase
{
    private readonly int _maxTeamSize = (int)rules["max_team_size"];
    private Division? _addedDivision;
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

        int freeSpace = _maxTeamSize - (team.Size - division.Size);
        var divisionFromQueue = queue.Pop(battleType, newBattleGroup, division.Size + freeSpace, random);
        if (divisionFromQueue is null)
            return null;

        newBattleGroup = newBattleGroup.AddDivision(currentTime, teamId, divisionFromQueue);

        _removedDivision = division;
        _addedDivision = divisionFromQueue;
        return newBattleGroup;
    }

    public override void OnApproved(QueueManager queue, string battleType)
    {
        if (_removedDivision != null)
            queue.Enqueue(battleType, _removedDivision);
        _addedDivision = null;
        _removedDivision = null;
    }

    public override void OnRejected(QueueManager queue, string battleType)
    {
        if (_addedDivision != null)
            queue.Enqueue(battleType, _addedDivision);
        _addedDivision = null;
        _removedDivision = null;
    }
}
