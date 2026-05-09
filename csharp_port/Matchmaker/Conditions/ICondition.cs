namespace Matchmaker.Conditions;

using Matchmaker.Domain;

public interface ICondition
{
    int Check(BattleGroup battleGroup);
}
