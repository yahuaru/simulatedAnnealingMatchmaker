namespace Matchmaker.Actions;

public static class RandomActionsGenerator
{
    public static IEnumerable<ActionBase> Generate(Dictionary<string, object> rules, Random random)
    {
        yield return new AddTeamsAction(rules);
        yield return new RemoveTeamAction(rules);

        var actions = new List<ActionBase>
        {
            new AddDivisionAction(rules),
            new RemoveDivisionAction(),
            new SwapDivisionsFromQueueAction(rules),
            new SwapDivisionsAction(rules)
        };
        Shuffle(actions, random);
        foreach (var action in actions)
            yield return action;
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
