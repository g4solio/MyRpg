using MyRpg.Core;

namespace MyRpg.Rules;

/// <summary>The words a rule file uses, in one place. What each one means is in docs/rule-files.md.</summary>
internal static class Keywords
{
    public const string Name = "name";
    public const string Groups = "groups";
    public const string Stacks = "stacks";
    public const string Sheet = "sheet";
    public const string Features = "features";
    public const string Checks = "checks";
    public const string Choose = "choose";
    public const string Pick = "pick";
    public const string From = "from";
    public const string With = "with";
    public const string Levels = "levels";
    public const string AsFirstClass = "as_first_class";
    public const string Condition = "if";

    /// <summary>The value every class level adds 1 to. A class counts its own levels too: "Monk" in "MonkLevel".</summary>
    public const string Level = "Level";

    public static readonly IReadOnlyDictionary<string, Operation> Operations = new Dictionary<string, Operation>
    {
        ["add"] = Operation.Add,
        ["at_least"] = Operation.AtLeast,
        ["at_most"] = Operation.AtMost,
    };

    public static string Of(Operation operation) =>
        Operations.Single(keyword => keyword.Value == operation).Key;
}
