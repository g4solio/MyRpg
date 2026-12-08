namespace MyRpg.Core;

/// <summary>Something a character can do, in words rather than numbers, and the layer that grants it.</summary>
public record Feature(string Name, string Description, string Source);
