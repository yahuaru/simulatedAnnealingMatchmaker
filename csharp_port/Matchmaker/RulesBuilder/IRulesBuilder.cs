namespace Matchmaker.RulesBuilder;

using Matchmaker.Queue;
using Matchmaker.Rules;

public interface IRulesBuilder
{
    IRulesCollection BuildRulesCollection(Dictionary<string, object> rules);
    IQueueKeyBuilder BuildQueueKeyBuilder(Dictionary<string, object> rules);
}
