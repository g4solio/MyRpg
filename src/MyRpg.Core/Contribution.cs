namespace MyRpg.Core;

/// <summary>One part of a value: which layer added it, how much, and which values it read to decide.</summary>
public record Contribution(string Source, double Amount, IReadOnlyCollection<string> Reads);
