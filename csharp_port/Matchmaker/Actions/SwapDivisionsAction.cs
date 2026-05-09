namespace Matchmaker.Actions;

using Matchmaker.Domain;
using Matchmaker.Queue;

public class SwapDivisionsAction(Dictionary<string, object> rules) : ActionBase
{
    private readonly int _maxTeamSize = (int)rules["max_team_size"];

    public override BattleGroup? Execute(double currentTime, QueueManager queue, string battleType, BattleGroup battleGroup, Random random)
    {
        if (battleGroup.IsEmpty())
            return null;

        var teamsList = battleGroup.Teams.Select((team, i) => (i, team)).ToList();
        if (teamsList.Count < 2)
            return null;

        var teamEntry = teamsList[random.Next(teamsList.Count)];
        teamsList.Remove(teamEntry);
        var (teamId, team) = teamEntry;
        var (otherTeamId, otherTeam) = teamsList[random.Next(teamsList.Count)];

        if (team.Size == 0 && otherTeam.Size == 0)
            return null;

        Division? division = null;
        if (team.Size != 0)
            division = team.Divisions[random.Next(team.Divisions.Count)];

        Division? otherDivision = null;
        if (otherTeam.Size != 0)
            otherDivision = otherTeam.Divisions[random.Next(otherTeam.Divisions.Count)];

        if (division is not null && otherDivision is not null)
        {
            if (division.Size <= otherDivision.Size + _maxTeamSize - otherTeam.Size
                && otherDivision.Size <= division.Size + _maxTeamSize - team.Size)
            {
                var bg = battleGroup.SwapDivision(currentTime, teamId, division, otherDivision);
                bg = bg.SwapDivision(currentTime, otherTeamId, otherDivision, division);
                return bg;
            }
        }
        else if (division is not null && division.Size <= _maxTeamSize - otherTeam.Size)
        {
            var bg = battleGroup.RemoveDivision(currentTime, teamId, division);
            bg = bg.AddDivision(currentTime, otherTeamId, division);
            return bg;
        }
        else if (otherDivision is not null && otherDivision.Size <= _maxTeamSize - team.Size)
        {
            var bg = battleGroup.AddDivision(currentTime, teamId, otherDivision);
            bg = bg.RemoveDivision(currentTime, otherTeamId, otherDivision);
            return bg;
        }

        return null;
    }
}
