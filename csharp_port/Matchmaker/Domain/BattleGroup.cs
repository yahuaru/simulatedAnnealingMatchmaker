namespace Matchmaker.Domain;

using System.Collections;
using System.Text;

public class BattleGroup : IEnumerable<Team>
{
    public List<Team> Teams { get; }
    public double WaitTime { get; }

    public BattleGroup(List<Team>? teams = null, double currentTime = 0)
    {
        Teams = teams ?? new List<Team>();
        WaitTime = 0;
        if (!IsEmpty())
        {
            var enqueueTime = Teams.Where(t => t.Size != 0).Min(t => t.MinEnqueueTime);
            WaitTime = currentTime - enqueueTime;
        }
    }

    public bool IsEmpty() => !Teams.Any(t => t.Size != 0);

    public int Size() => Teams.Count;

    public BattleGroup AddDivision(double currentTime, int teamId, Division division)
    {
        var newTeams = new List<Team>(Teams);
        newTeams[teamId] = newTeams[teamId].Copy();
        newTeams[teamId].AddDivision(division);
        return new BattleGroup(newTeams, currentTime);
    }

    public BattleGroup RemoveDivision(double currentTime, int teamId, Division division)
    {
        var newTeams = new List<Team>(Teams);
        newTeams[teamId] = newTeams[teamId].Copy();
        newTeams[teamId].RemoveDivision(division);
        return new BattleGroup(newTeams, currentTime);
    }

    public BattleGroup SwapDivision(double currentTime, int teamId, Division removedDivision, Division addedDivision)
    {
        var newTeams = new List<Team>(Teams);
        newTeams[teamId] = newTeams[teamId].Copy();
        newTeams[teamId].RemoveDivision(removedDivision);
        newTeams[teamId].AddDivision(addedDivision);
        return new BattleGroup(newTeams, currentTime);
    }

    public BattleGroup ExtendSize(double currentTime, int teamsNum)
    {
        var teams = new List<Team>(Teams);
        for (int i = teams.Count; i < teamsNum; i++)
            teams.Add(new Team());
        return new BattleGroup(teams, currentTime);
    }

    public BattleGroup RemoveTeam(double currentTime, int teamId)
    {
        var teams = new List<Team>(Teams);
        teams.RemoveAt(teamId);
        return new BattleGroup(teams, currentTime);
    }

    public IEnumerator<Team> GetEnumerator() => Teams.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine("battleGroup[");
        foreach (var team in Teams)
            sb.AppendLine($"\t{team}");
        sb.AppendLine("\t]");
        return sb.ToString();
    }
}
