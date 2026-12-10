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

    /// <summary>
    /// The kinds of layer this is, like "Skill Proficiency", or "Wizard Spell" and "Sorcerer Spell" together.
    /// A choice can offer a whole group.
    /// </summary>
    public IReadOnlyList<string> Groups { get; init; } = [];

    /// <summary>Whether one choice can pick this layer more than once, like +1 to an ability score.</summary>
    public bool Stacks { get; init; }
}
