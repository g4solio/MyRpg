namespace MyRpg.Core;

/// <summary>
/// One step in the making of a value: which layer asked for it, what it does,
/// and which values the rule read to decide.
/// </summary>
public record Contribution(string Source, Operation Operation, double Amount, IReadOnlyCollection<string> Reads)
{
    internal double ApplyTo(double total) => Operation switch
    {
        Operation.Add => total + Amount,
        Operation.AtLeast => Math.Max(total, Amount),
        Operation.AtMost => Math.Min(total, Amount),
        _ => throw new ArgumentOutOfRangeException(nameof(Operation), Operation, "Unknown operation.")
    };
}
