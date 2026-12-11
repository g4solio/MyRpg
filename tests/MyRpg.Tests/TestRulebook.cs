namespace MyRpg.Tests;

public static class TestRulebook
{
    /// <summary>The made-up rules of the tests folder.</summary>
    public static Rulebook Load() =>
        Rulebook.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Rulebook"));

    /// <summary>The real D&amp;D 5e rules of the repository.</summary>
    public static Rulebook Dnd5e() =>
        Rulebook.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "rules", "dnd5e"));

    /// <summary>The courier game of the repository: a second game, with nothing of D&amp;D in it.</summary>
    public static Rulebook Couriers() => Rulebook.Load(CouriersFolder);

    /// <summary>Where the rule files of the courier game are.</summary>
    public static string CouriersFolder =>
        Path.Combine(TestContext.CurrentContext.TestDirectory, "rules", "couriers");
}
