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
