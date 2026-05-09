using Matchmaker;
using Matchmaker.Domain;

const int TeamsNum = 3;
const int TeamSize = 3;

var rules = new Dictionary<string, Dictionary<string, object>>
{
    ["test_battle_group"] = new()
    {
        ["type"] = "base",
        ["teams_num"] = TeamsNum,
        ["min_team_size"] = TeamSize,
        ["max_team_size"] = TeamSize,
        ["player_type_num_diff"] = new Dictionary<PlayerType, int>
        {
            [PlayerType.Alpha] = 0,
            [PlayerType.Beta] = 0,
            [PlayerType.Gamma] = 0,
        },
        ["initial_temperature"] = 3,
    }
};

// Test 1: basic exact division sizes
{
    var random = new Random(42);
    var mm = new SimpleMatchmaker(rules, random);

    int index = 0;
    var divisions = new List<Division>();
    for (int i = 0; i < TeamsNum; i++)
    {
        var division = new Division(++index);
        division.AddPlayer(new Player(PlayerType.Alpha, 0));
        mm.EnqueueDivision("test_battle_group", division);
        divisions.Add(division);
    }
    for (int i = 0; i < TeamsNum; i++)
    {
        var division = new Division(++index);
        division.AddPlayer(new Player(PlayerType.Beta, 0));
        mm.EnqueueDivision("test_battle_group", division);
        divisions.Add(division);
    }
    for (int i = 0; i < TeamsNum; i++)
    {
        var division = new Division(++index);
        division.AddPlayer(new Player(PlayerType.Gamma, 0));
        mm.EnqueueDivision("test_battle_group", division);
        divisions.Add(division);
    }

    var battleGroup = mm.Process();
    if (battleGroup == null) throw new Exception("Test 1 failed: battleGroup is null");
    if (battleGroup.Size() != TeamsNum) throw new Exception($"Test 1 failed: expected {TeamsNum} teams, got {battleGroup.Size()}");

    foreach (var team in battleGroup.Teams)
    {
        if (team.Size != TeamSize) throw new Exception($"Test 1 failed: expected team size {TeamSize}, got {team.Size}");
        foreach (var division in team.Divisions)
        {
            if (!divisions.Remove(division))
                throw new Exception("Test 1 failed: unexpected division");
        }
    }

    var teams = battleGroup.Teams;
    for (int i = 0; i < teams.Count; i++)
    {
        for (int j = i; j < teams.Count; j++)
        {
            foreach (PlayerType pt in Enum.GetValues(typeof(PlayerType)))
            {
                int typeNum = teams[i].PlayersTypesNum[pt];
                int otherTypeNum = teams[j].PlayersTypesNum[pt];
                int delta = Math.Abs(typeNum - otherTypeNum);
                int maxDiff = ((Dictionary<PlayerType, int>)rules["test_battle_group"]["player_type_num_diff"])[pt];
                if (delta > maxDiff)
                    throw new Exception($"Test 1 failed: player type diff exceeded for {pt}");
            }
        }
    }
    Console.WriteLine("Test 1 passed: processBattleGroup");
}

// Test 2: mixed-size divisions
{
    var random = new Random(42);
    var mm = new SimpleMatchmaker(rules, random);
    var divisions = new List<Division>
    {
        new Division(0, new List<Player> { new Player(PlayerType.Gamma, 0), new Player(PlayerType.Beta, 0) }),
        new Division(1, new List<Player> { new Player(PlayerType.Alpha, 0) }),
        new Division(2, new List<Player> { new Player(PlayerType.Beta, 0), new Player(PlayerType.Alpha, 0) }),
        new Division(3, new List<Player> { new Player(PlayerType.Gamma, 0) }),
        new Division(4, new List<Player> { new Player(PlayerType.Alpha, 0), new Player(PlayerType.Beta, 0), new Player(PlayerType.Gamma, 0) }),
    };

    foreach (var division in divisions)
        mm.EnqueueDivision("test_battle_group", division);

    var battleGroup = mm.Process();
    if (battleGroup == null) throw new Exception("Test 2 failed: battleGroup is null");
    if (battleGroup.Size() != TeamsNum) throw new Exception($"Test 2 failed: expected {TeamsNum} teams, got {battleGroup.Size()}");

    var remaining = new List<Division>(divisions);
    foreach (var team in battleGroup.Teams)
    {
        if (team.Size != TeamSize) throw new Exception($"Test 2 failed: expected team size {TeamSize}, got {team.Size}");
        foreach (var division in team.Divisions)
        {
            if (!remaining.Remove(division))
                throw new Exception("Test 2 failed: unexpected division");
        }
    }

    var teams = battleGroup.Teams;
    for (int i = 0; i < teams.Count; i++)
    {
        for (int j = i; j < teams.Count; j++)
        {
            foreach (PlayerType pt in Enum.GetValues(typeof(PlayerType)))
            {
                int typeNum = teams[i].PlayersTypesNum[pt];
                int otherTypeNum = teams[j].PlayersTypesNum[pt];
                int delta = Math.Abs(typeNum - otherTypeNum);
                int maxDiff = ((Dictionary<PlayerType, int>)rules["test_battle_group"]["player_type_num_diff"])[pt];
                if (delta > maxDiff)
                    throw new Exception($"Test 2 failed: player type diff exceeded for {pt}");
            }
        }
    }
    Console.WriteLine("Test 2 passed: processDifferentSizeDivisionsBattleGroup");
}

Console.WriteLine("All tests passed.");
