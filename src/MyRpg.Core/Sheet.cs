namespace MyRpg.Core;

/// <summary>The numbers of a character, each one with the story of where it comes from.</summary>
public class Sheet
{
    private readonly OrderedDictionary<string, List<Contribution>> _contributions = new();

    internal Sheet()
    {
    }

    /// <summary>The names of the values, in the order the rules first mention them: the base rules come first.</summary>
    public IEnumerable<string> Values => _contributions.Keys;

    public double this[string value] => Defines(value)
        ? ValueOrZero(value)
        : throw new KeyNotFoundException($"The sheet has no value named '{value}'.");

    /// <summary>What the character can do, in the order the layers grant it.</summary>
    public IReadOnlyList<Feature> Features { get; internal set; } = [];

    /// <summary>The checks the character does not pass, in the order the layers ask them.</summary>
    public IReadOnlyList<Check> FailedChecks { get; internal set; } = [];

    public bool Defines(string value) => _contributions.ContainsKey(value);

    /// <summary>
    /// The steps that make up the value, in the order they are applied: read from top to bottom, they give the value.
    /// Operations come in the order of <see cref="Operation"/>. Within one operation the layers keep their order:
    /// the base rules, what the player entered, then the layers as the character got them.
    /// </summary>
    public IReadOnlyList<Contribution> Explain(string value) =>
        _contributions.TryGetValue(value, out var contributions) ? contributions : [];

    internal double ValueOrZero(string value) =>
        Explain(value).Aggregate(0.0, (total, contribution) => contribution.ApplyTo(total));

    internal void Add(string value, Contribution contribution)
    {
        if (!_contributions.ContainsKey(value))
            _contributions[value] = new List<Contribution>();

        // Contributions arrive in layer order; this is the one place that puts them in operation order.
        var contributions = _contributions[value];
        var position = contributions.FindLastIndex(other => other.Operation <= contribution.Operation) + 1;
        contributions.Insert(position, contribution);
    }

    internal IEnumerable<string> DifferencesWith(Sheet other) =>
        Values.Union(other.Values)
            .Where(value => Defines(value) != other.Defines(value) || ValueOrZero(value) != other.ValueOrZero(value));
}
