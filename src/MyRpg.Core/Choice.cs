namespace MyRpg.Core;

/// <summary>
/// A question a layer asks the player: pick this many layers out of the ones on offer.
/// What is on offer is a list of names, each the name of a layer or of a whole group of layers.
/// </summary>
public record Choice(string Name, int Pick, IReadOnlyList<string> From, string Source)
{
    public bool Allows(Layer layer) =>
        From.Contains(layer.Name) || (layer.Group != null && From.Contains(layer.Group));
}
