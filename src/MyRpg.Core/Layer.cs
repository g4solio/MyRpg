namespace MyRpg.Core;

/// <summary>A named group of rules a character can have: a race, a class level, a feat, an item.</summary>
public record Layer(string Name, IReadOnlyList<IRule> Rules);
