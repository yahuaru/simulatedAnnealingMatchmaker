namespace Matchmaker.Rules;

public record RulesState(double Temperature, int Penalty, Dictionary<string, object> Rules);
