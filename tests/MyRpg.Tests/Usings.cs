global using FluentAssertions;
global using MyRpg.Core;
global using MyRpg.Rules;
global using NUnit.Framework;

public static class TestRulebook
{
    public static Rulebook Load() =>
        Rulebook.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Rulebook"));
}
