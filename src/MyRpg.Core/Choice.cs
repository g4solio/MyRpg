namespace MyRpg.Core;

/// <summary>
/// A question a layer asks the player: pick this many layers out of the ones on offer.
/// <code>
///   Monk 1
///     |
///     +-- choose "Skills", pick 2, from:
///           |
///           +-- "Stealth Proficiency"  -->  the layer with that name
///           +-- "Skill Proficiency"    -->  every layer in that group
/// </code>
/// So a name in <see cref="From"/> stands for one layer, or for all the layers of a group.
/// See docs/rule-files.md, "Choices".
/// </summary>
public record Choice(string Name, int Pick, IReadOnlyList<string> From, string Source)
{
    public bool Allows(Layer layer) => From.Contains(layer.Name) || layer.Groups.Any(From.Contains);
}
