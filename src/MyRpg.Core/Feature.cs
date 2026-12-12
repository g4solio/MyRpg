namespace MyRpg.Core;

/// <summary>
/// Something a character can do, in words rather than numbers, and the layer that grants it.
/// A description can follow the sheet, like "Regain 1d10 + 4 hit points." at level 4: the layer then says how
/// with <see cref="Describe"/>, and the sheet lists the feature with its description worked out.
/// </summary>
public record Feature(string Name, string Description, string Source)
{
    /// <summary>Works the description out from the settled sheet. Without it the description stays as it is.</summary>
    public Func<SheetReader, string>? Describe { get; init; }
}
