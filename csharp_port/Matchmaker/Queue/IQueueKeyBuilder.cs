namespace Matchmaker.Queue;

using Matchmaker.Domain;

public interface IQueueKeyBuilder
{
    QueueKey GetDivisionKey(Division division);
    List<List<object>> GetAvailableKeys(BattleGroup battleGroup);
}
