namespace Matchmaker.Queue;

using Matchmaker.Domain;

public class Queue
{
    private readonly Dictionary<int, List<QueueEntry>> _queueBySize = new();
    private const double PopPriorityCoefficient = 0.2;

    public bool IsEmpty() => _queueBySize.Count == 0;

    public void Enqueue(Division division)
    {
        var entry = new QueueEntry(division.EnqueueTime, division.Id, division);
        if (!_queueBySize.TryGetValue(division.Size, out var list))
        {
            list = new List<QueueEntry>();
            _queueBySize[division.Size] = list;
        }
        InsertSorted(list, entry);
    }

    private static void InsertSorted(List<QueueEntry> list, QueueEntry entry)
    {
        int idx = list.BinarySearch(entry, Comparer<QueueEntry>.Create((a, b) => a.Priority.CompareTo(b.Priority)));
        if (idx < 0) idx = ~idx;
        list.Insert(idx, entry);
    }

    public void Dequeue(Division division)
    {
        if (!_queueBySize.TryGetValue(division.Size, out var list))
            return;
        int index = list.FindIndex(e => e.DivisionId == division.Id);
        if (index >= 0)
            list.RemoveAt(index);
        if (list.Count == 0)
            _queueBySize.Remove(division.Size);
    }

    public Division? Pop(int size, Random random)
    {
        if (_queueBySize.Count == 0)
            return null;

        var fitKeySizes = _queueBySize.Keys.Where(k => k <= size).ToList();
        Shuffle(fitKeySizes, random);

        foreach (var keySize in fitKeySizes)
        {
            var list = _queueBySize[keySize];
            int maxIndex = Math.Max(0, (int)(list.Count * PopPriorityCoefficient));
            int index = random.Next(0, maxIndex + 1);
            if (index >= list.Count) index = list.Count - 1;
            var entry = list[index];
            list.RemoveAt(index);
            if (list.Count == 0)
                _queueBySize.Remove(keySize);
            return entry.Division;
        }

        return null;
    }

    public void Clear() => _queueBySize.Clear();

    private static void Shuffle<T>(List<T> list, Random random)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
