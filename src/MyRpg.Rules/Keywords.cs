using MyRpg.Core;

namespace MyRpg.Rules;

/// <summary>The words a rule file uses, in one place.</summary>
internal static class Keywords
{
    public const string Name = "name";
    public const string Group = "group";
    public const string Sheet = "sheet";
    public const string Features = "features";
    public const string Choose = "choose";
    public const string Pick = "pick";
    public const string From = "from";
    public const string Levels = "levels";
    public const string Condition = "if";

    public static readonly IReadOnlyDictionary<string, Operation> Operations = new Dictionary<string, Operation>
    {
        ["add"] = Operation.Add,
        ["at_least"] = Operation.AtLeast,
    };

    public static string Of(Operation operation) =>
        Operations.Single(keyword => keyword.Value == operation).Key;
}
