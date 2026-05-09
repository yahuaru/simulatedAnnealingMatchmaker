namespace Matchmaker.Collector;

using Matchmaker.Actions;
using Matchmaker.Domain;
using Matchmaker.Queue;
using Matchmaker.Rules;

public class GroupCollector
{
    private readonly string _battleType;
    private readonly QueueManager _queue;
    private readonly IRulesCollection _rulesCollection;
    private readonly Random _random;

    private int _currentIteration;
    private BattleGroup _battleGroup;
    private RulesState _currentState;

    public GroupCollector(QueueManager queue, string battleType, IRulesCollection rulesCollection, Random random)
    {
        _queue = queue;
        _battleType = battleType;
        _rulesCollection = rulesCollection;
        _random = random;
        _battleGroup = new BattleGroup();
        _currentState = _rulesCollection.GetState(_battleGroup);
    }

    public void Cleanup()
    {
        foreach (var team in _battleGroup.Teams)
            foreach (var division in team.Divisions)
                _queue.Enqueue(_battleType, division);
    }

    public (ProcessResult, BattleGroup?) ProcessBattleGroups(double currentTime)
    {
        var (candidate, appliedAction) = GenerateCandidate(currentTime, _battleGroup, _currentState.Rules);
        if (candidate is null || appliedAction is null)
            return (ProcessResult.NoActions, null);

        var candidateState = _rulesCollection.GetState(candidate);

        if (candidateState.Penalty == 0)
        {
            AcceptCandidate(candidate, candidateState, appliedAction);
            return (ProcessResult.Collected, candidate);
        }

        if (candidateState.Penalty > _currentState.Penalty)
        {
            double currentTemperature = candidateState.Temperature;
            if (_currentIteration > 0)
                currentTemperature = candidateState.Temperature / Math.Log(1 + _currentIteration);

            double probability = Math.Exp(-(candidateState.Penalty - _currentState.Penalty) / currentTemperature);
            if (_random.NextDouble() < probability)
                AcceptCandidate(candidate, candidateState, appliedAction);
            else
                RejectCandidate(appliedAction);
        }
        else
        {
            AcceptCandidate(candidate, candidateState, appliedAction);
        }

        _currentIteration++;
        return (ProcessResult.NotCollected, null);
    }

    private void AcceptCandidate(BattleGroup candidate, RulesState candidateState, ActionBase appliedAction)
    {
        _currentState = candidateState;
        _battleGroup = candidate;
        appliedAction.OnApproved(_queue, _battleType);
    }

    private void RejectCandidate(ActionBase appliedAction)
    {
        appliedAction.OnRejected(_queue, _battleType);
    }

    private (BattleGroup?, ActionBase?) GenerateCandidate(double currentTime, BattleGroup battleGroup, Dictionary<string, object> rules)
    {
        foreach (var action in RandomActionsGenerator.Generate(rules, _random))
        {
            var newBattleGroup = action.Execute(currentTime, _queue, _battleType, battleGroup, _random);
            if (newBattleGroup is not null)
                return (newBattleGroup, action);
        }
        return (null, null);
    }
}
