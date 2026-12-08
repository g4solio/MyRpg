namespace MyRpg.Core;

/// <summary>The numbers of a character, each one with the story of where it comes from.</summary>
public class Sheet
{
    private readonly Dictionary<string, List<Contribution>> _contributions = new();

    internal Sheet()
    {
    }

    public IEnumerable<string> Values => _contributions.Keys;

    public double this[string value] => Defines(value)
        ? ValueOrZero(value)
        : throw new KeyNotFoundException($"The sheet has no value named '{value}'.");

    public bool Defines(string value) => _contributions.ContainsKey(value);

    /// <summary>Every contribution that makes up the value, in the order the layers were applied.</summary>
    public IReadOnlyList<Contribution> Explain(string value) =>
        _contributions.TryGetValue(value, out var contributions) ? contributions : [];

    internal double ValueOrZero(string value) => Explain(value).Sum(contribution => contribution.Amount);

    internal void Add(string value, Contribution contribution)
    {
        if (!_contributions.ContainsKey(value))
            _contributions[value] = new List<Contribution>();

        _contributions[value].Add(contribution);
    }

    internal IEnumerable<string> DifferencesWith(Sheet other) =>
        Values.Union(other.Values)
            .Where(value => Defines(value) != other.Defines(value) || ValueOrZero(value) != other.ValueOrZero(value));
}
