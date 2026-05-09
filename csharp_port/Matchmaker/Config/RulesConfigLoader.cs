using System.Globalization;
using Matchmaker.Domain;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Matchmaker.Config;

public static class RulesConfigLoader
{
    /// <summary>
    /// Loads battle type rules from a YAML file.
    /// Returns a map: battle_type_name -> rules dictionary.
    /// </summary>
    public static Dictionary<string, Dictionary<string, object>> LoadFromFile(string path)
    {
        var yaml = File.ReadAllText(path);
        return LoadFromYaml(yaml);
    }

    /// <summary>
    /// Parses raw YAML text into battle type rules dictionaries.
    /// </summary>
    public static Dictionary<string, Dictionary<string, object>> LoadFromYaml(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var raw = deserializer.Deserialize<object>(yaml);
        var normalized = Normalize(raw);

        if (normalized is not Dictionary<string, object> top)
            throw new InvalidOperationException("YAML root must be a mapping (battle_type -> rules).");

        var result = new Dictionary<string, Dictionary<string, object>>();
        foreach (var kv in top)
        {
            if (kv.Value is not Dictionary<string, object> rules)
                throw new InvalidOperationException($"Rules for '{kv.Key}' must be a mapping.");
            result[kv.Key] = NormalizeRules(rules);
        }

        return result;
    }

    /// <summary>
    /// Recursively normalize YamlDotNet's Dictionary{object,object} / List{object} into strongly-typed equivalents.
    /// </summary>
    private static object Normalize(object obj)
    {
        if (obj is Dictionary<object, object?> dict)
        {
            var result = new Dictionary<string, object>();
            foreach (var kv in dict)
            {
                string key = kv.Key?.ToString() ?? string.Empty;
                result[key] = Normalize(kv.Value!);
            }
            return result;
        }

        if (obj is List<object?> list)
        {
            return list.Select(v => Normalize(v!)).ToList();
        }

        if (obj is long l)
            return (int)l;

        if (obj is double d)
        {
            if (Math.Abs(d - Math.Truncate(d)) < double.Epsilon)
                return (int)d;
            return d;
        }

        if (obj is string s)
        {
            // Enum normalization for convenience
            if (Enum.TryParse<PlayerType>(s, true, out var pt))
                return pt;
            return s;
        }

        return obj;
    }

    /// <summary>
    /// Post-processes a rules dictionary to fix specific value types.
    /// </summary>
    private static Dictionary<string, object> NormalizeRules(Dictionary<string, object> rules)
    {
        var result = new Dictionary<string, object>();
        foreach (var (key, value) in rules)
        {
            if (key == "player_type_num_diff" && value is Dictionary<string, object> diff)
            {
                var typed = new Dictionary<PlayerType, int>();
                foreach (var dkv in diff)
                {
                    var pk = Enum.Parse<PlayerType>(dkv.Key, true);
                    typed[pk] = Convert.ToInt32(dkv.Value);
                }
                result[key] = typed;
            }
            else if (key == "by_time" && value is Dictionary<string, object> byTimeRaw)
            {
                var byTime = new Dictionary<double, Dictionary<string, object>>();
                foreach (var tkv in byTimeRaw)
                {
                    double timeKey = double.Parse(tkv.Key, CultureInfo.InvariantCulture);
                    var timeRules = NormalizeRules((Dictionary<string, object>)tkv.Value);
                    byTime[timeKey] = timeRules;
                }
                result[key] = byTime;
            }
            else if (value is Dictionary<string, object> nestedDict)
            {
                result[key] = NormalizeRules(nestedDict);
            }
            else if (value is List<object> list)
            {
                result[key] = list;
            }
            else
            {
                result[key] = value;
            }
        }
        return result;
    }

    /// <summary>
    /// Parses a scalar string to int, double, or keeps as string.
    /// </summary>
    public static object ParseScalar(string s)
    {
        if (int.TryParse(s, out var i)) return i;
        if (double.TryParse(s, CultureInfo.InvariantCulture, out var d)) return d;
        return s;
    }
}
