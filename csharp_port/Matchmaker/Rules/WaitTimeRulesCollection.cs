namespace Matchmaker.Rules;

using Matchmaker.Domain;

public class WaitTimeRulesCollection(List<double> timeIntervals, List<IRulesCollection> rulesCollections) : IRulesCollection
{
    public RulesState GetState(BattleGroup battleGroup)
    {
        int index = BisectRight(timeIntervals, battleGroup.WaitTime) - 1;
        if (index < 0) index = 0;
        return rulesCollections[index].GetState(battleGroup);
    }

    private static int BisectRight(List<double> list, double value)
    {
        int lo = 0, hi = list.Count;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            if (list[mid] <= value)
                lo = mid + 1;
            else
                hi = mid;
        }
        return lo;
    }
}
