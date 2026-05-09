namespace Matchmaker.Rules;

using Matchmaker.Conditions;
using Matchmaker.Domain;

public class BaseRulesCollection(Dictionary<string, object> rules, double initialTemperature, List<ICondition> conditions) : IRulesCollection
{
    private readonly Dictionary<string, object> _rules = rules;
    private readonly double _initialTemperature = initialTemperature;
    private readonly List<ICondition> _conditions = conditions;

    public RulesState GetState(BattleGroup battleGroup)
    {
        int penalty = _conditions.Sum(c => c.Check(battleGroup));
        return new RulesState(_initialTemperature, penalty, _rules);
    }
}
