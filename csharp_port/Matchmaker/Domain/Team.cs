namespace Matchmaker.Domain;

public class Team
{
    public List<Division> Divisions { get; private set; }
    public Dictionary<PlayerType, int> PlayersTypesNum { get; private set; }
    public int Size { get; private set; }
    public double MinEnqueueTime { get; private set; }
    public int MaxLevel { get; private set; }

    public Team(List<Division>? division = null)
    {
        Divisions = division ?? new List<Division>();
        PlayersTypesNum = new Dictionary<PlayerType, int>();
        foreach (PlayerType pt in Enum.GetValues(typeof(PlayerType)))
            PlayersTypesNum[pt] = 0;
        Size = 0;
        MinEnqueueTime = Divisions.Count > 0 ? Divisions.Min(d => d.EnqueueTime) : 0;
        MaxLevel = 0;
        foreach (var div in Divisions)
        {
            foreach (PlayerType pt in Enum.GetValues(typeof(PlayerType)))
                PlayersTypesNum[pt] += div.PlayersTypesNum[pt];
            Size += div.Size;
            MaxLevel = Math.Max(MaxLevel, div.MaxLevel);
        }
    }

    public void AddDivision(Division division)
    {
        Divisions.Add(division);
        foreach (PlayerType pt in Enum.GetValues(typeof(PlayerType)))
            PlayersTypesNum[pt] += division.PlayersTypesNum[pt];
        Size += division.Size;
        MinEnqueueTime = Divisions.Min(d => d.EnqueueTime);
        MaxLevel = Math.Max(MaxLevel, division.MaxLevel);
    }

    public void RemoveDivision(Division division)
    {
        Divisions.Remove(division);
        foreach (PlayerType pt in Enum.GetValues(typeof(PlayerType)))
            PlayersTypesNum[pt] -= division.PlayersTypesNum[pt];
        Size -= division.Size;
        MinEnqueueTime = Divisions.Count > 0 ? Divisions.Min(d => d.EnqueueTime) : 0;
        MaxLevel = Divisions.Count > 0 ? Divisions.Max(d => d.MaxLevel) : 0;
    }

    public Team Copy()
    {
        var team = new Team();
        team.Divisions = new List<Division>(Divisions);
        team.PlayersTypesNum = new Dictionary<PlayerType, int>(PlayersTypesNum);
        team.Size = Size;
        team.MinEnqueueTime = MinEnqueueTime;
        team.MaxLevel = MaxLevel;
        return team;
    }

    public override string ToString()
        => $"Team(divisions:[{string.Join(", ", Divisions)}], playersTypeNum:({string.Join(", ", PlayersTypesNum.Select(kv => $"{kv.Key}={kv.Value}"))}), size:{Size}, minEnqueueTime:{MinEnqueueTime})";
}
