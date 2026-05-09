namespace Matchmaker.Queue;

public class QueueKey : IEquatable<QueueKey>
{
    public List<object> Values { get; }

    public QueueKey(List<object> values) => Values = values;

    public bool Equals(QueueKey? other)
        => other != null && Values.SequenceEqual(other.Values);

    public override bool Equals(object? obj) => Equals(obj as QueueKey);

    public override int GetHashCode()
    {
        int hash = 0;
        foreach (var v in Values)
            hash = HashCode.Combine(hash, v?.GetHashCode() ?? 0);
        return hash;
    }
}
