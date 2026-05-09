namespace Matchmaker.Conditions;

public static class ConditionsBuilder
{
    public static List<ICondition> Build(Dictionary<string, object> rules)
    {
        var conditions = new List<ICondition>();
        if (rules.ContainsKey("teams_num"))
            conditions.Add(new GroupSizeCondition(rules));
        if (rules.ContainsKey("min_team_size") && rules.ContainsKey("max_team_size"))
            conditions.Add(new TeamSizeCondition(rules));
        if (rules.ContainsKey("player_type_num_diff") && rules.ContainsKey("teams_num"))
            conditions.Add(new PlayerTypeNumDifferenceCondition(rules));
        if (rules.ContainsKey("max_level_difference") && rules.ContainsKey("teams_num"))
            conditions.Add(new LevelDifferenceCondition(rules));
        return conditions;
    }
}
