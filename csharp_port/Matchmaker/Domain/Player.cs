namespace Matchmaker.Domain;

public class Player(PlayerType type, int level)
{
    public PlayerType Type { get; } = type;
    public int Level { get; } = level;

    public override string ToString() => $"Player(Type={Type}, Level={Level})";
}
