namespace Matchmaker.Actions;

using Matchmaker.Domain;
using Matchmaker.Queue;

public abstract class ActionBase
{
    public abstract BattleGroup? Execute(double currentTime, QueueManager queue, string battleType, BattleGroup battleGroup, Random random);

    public virtual void OnApproved(QueueManager queue, string battleType) { }

    public virtual void OnRejected(QueueManager queue, string battleType) { }
}
