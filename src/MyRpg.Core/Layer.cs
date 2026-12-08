namespace MyRpg.Core;

/// <summary>
/// A named group of rules a character can have: a race, a class level, a feat, an item.
/// </summary>
public record Layer(string Name, IReadOnlyList<IRule> Rules)
{
    /// <summary>What the layer lets the character do.</summary>
    public IReadOnlyList<Feature> Features { get; init; } = [];

    /// <summary>What the layer asks the player to pick.</summary>
    public IReadOnlyList<Choice> Choices { get; init; } = [];

    /// <summary>The kind of layer this is, like "Skill Proficiency". A choice can offer a whole group.</summary>
    public string? Group { get; init; }
}
