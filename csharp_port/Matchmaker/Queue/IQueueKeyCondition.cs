namespace Matchmaker.Queue;

using Matchmaker.Domain;

public interface IQueueKeyCondition
{
    object GetKey(Division division);
    List<object> GetAvailableKeys(BattleGroup battleGroup);
}
