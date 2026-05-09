namespace Matchmaker.Rules;

using Matchmaker.Domain;

public interface IRulesCollection
{
    RulesState GetState(BattleGroup battleGroup);
}
