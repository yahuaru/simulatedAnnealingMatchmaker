namespace Matchmaker.Queue;

using Matchmaker.Domain;

public class QueueManager
{
    private readonly Dictionary<string, IQueueKeyBuilder> _queueKeyBuilders;
    private readonly Dictionary<string, Dictionary<QueueKey, Queue>> _queues = new();

    public QueueManager(Dictionary<string, IQueueKeyBuilder> queueKeyBuilders)
    {
        _queueKeyBuilders = queueKeyBuilders;
    }

    public void Enqueue(string battleType, Division division)
    {
        var key = _queueKeyBuilders[battleType].GetDivisionKey(division);
        if (!_queues.TryGetValue(battleType, out var battleTypeQueues))
        {
            battleTypeQueues = new Dictionary<QueueKey, Queue>();
            _queues[battleType] = battleTypeQueues;
        }
        if (!battleTypeQueues.TryGetValue(key, out var queue))
        {
            queue = new Queue();
            battleTypeQueues[key] = queue;
        }
        queue.Enqueue(division);
    }

    public void Dequeue(string battleType, Division division)
    {
        var key = _queueKeyBuilders[battleType].GetDivisionKey(division);
        if (_queues.TryGetValue(battleType, out var battleTypeQueues) && battleTypeQueues.TryGetValue(key, out var queue))
            queue.Dequeue(division);
    }

    public Division? Pop(string battleType, BattleGroup battleGroup, int divisionSize, Random random)
    {
        if (!_queues.TryGetValue(battleType, out var battleTypeQueues))
            return null;

        var availableKeyVariants = _queueKeyBuilders[battleType].GetAvailableKeys(battleGroup);
        var divisionQueueKeys = new List<QueueKey>();
        foreach (var queueKey in battleTypeQueues.Keys)
        {
            bool matches = true;
            for (int i = 0; i < queueKey.Values.Count; i++)
            {
                if (i >= availableKeyVariants.Count || !availableKeyVariants[i].Contains(queueKey.Values[i]))
                {
                    matches = false;
                    break;
                }
            }
            if (matches) divisionQueueKeys.Add(queueKey);
        }
        Shuffle(divisionQueueKeys, random);

        foreach (var queueKey in divisionQueueKeys)
        {
            var queue = battleTypeQueues[queueKey];
            if (!queue.IsEmpty())
                return queue.Pop(divisionSize, random);
        }

        return null;
    }

    private static void Shuffle<T>(List<T> list, Random random)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
