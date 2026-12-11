global using FluentAssertions;
global using MyRpg.Core;
global using MyRpg.Rules;
global using NUnit.Framework;

public static class TestRulebook
{
    /// <summary>The made-up rules of the tests folder.</summary>
    public static Rulebook Load() =>
        Rulebook.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Rulebook"));

    /// <summary>The real D&amp;D 5e rules of the repository.</summary>
    public static Rulebook Dnd5e() =>
        Rulebook.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "rules", "dnd5e"));
}

public static class TestCharacters
{
    /// <summary>Answers what the D&amp;D base rules ask: the class the character starts with.</summary>
    public static Character WithFirstClass(this Character character, Rulebook rules, string className)
    {
        character.Choose(character.ChoiceNamed("First Class"), rules.Layer($"{className} as first class"));
        return character;
    }

    /// <summary>Adds the levels of a class, from the first to the one given.</summary>
    public static Character WithLevels(this Character character, Rulebook rules, string className, int upTo)
    {
        for (var level = 1; level <= upTo; level++)
            character.Add(rules.Layer($"{className} {level}"));

        return character;
    }

    /// <summary>The choice of this name that the character's layers ask.</summary>
    public static Choice ChoiceNamed(this Character character, string name) =>
        character.Choices.Single(choice => choice.Name == name);

    public static IEnumerable<string> FeatureNames(this Character character) =>
        character.Sheet.Features.Select(feature => feature.Name);

    /// <summary>The checks the character does not pass, each with the layer that asks it: "Base: Strength is at most 20".</summary>
    public static IEnumerable<string> FailedChecks(this Character character) =>
        character.Sheet.FailedChecks.Select(check => $"{check.Source}: {check.Name}");

    /// <summary>A value that a class gives only from some level on counts as 0 before it.</summary>
    public static double ValueOrZero(this Sheet sheet, string value) => sheet.Defines(value) ? sheet[value] : 0;
}
