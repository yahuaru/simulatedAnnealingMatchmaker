namespace Matchmaker.Domain;

public class Division
{
    public int Id { get; }
    public List<Player> Players { get; }
    public int Size { get; private set; }
    public Dictionary<PlayerType, int> PlayersTypesNum { get; }
    public int MaxLevel { get; private set; }
    public double EnqueueTime { get; }

    public Division(int divisionId, List<Player>? players = null, double enqueueTime = 0.0)
    {
        Id = divisionId;
        Players = players ?? new List<Player>();
        Size = Players.Count;
        PlayersTypesNum = new Dictionary<PlayerType, int>();
        foreach (PlayerType pt in Enum.GetValues(typeof(PlayerType)))
            PlayersTypesNum[pt] = 0;
        MaxLevel = 0;
        foreach (var player in Players)
        {
            PlayersTypesNum[player.Type] += 1;
            MaxLevel = Math.Max(MaxLevel, player.Level);
        }
        EnqueueTime = enqueueTime;
    }

    public void AddPlayer(Player player)
    {
        Size += 1;
        Players.Add(player);
        PlayersTypesNum[player.Type] += 1;
        MaxLevel = Math.Max(MaxLevel, player.Level);
    }

    public override string ToString()
        => $"Division(players=[{string.Join(", ", Players)}], playersTypeNum=({string.Join(", ", PlayersTypesNum.Select(kv => $"{kv.Key}={kv.Value}"))}), maxLevel={MaxLevel}, size={Size})";
}
