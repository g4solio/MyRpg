namespace MyRpg.Tests;

/// <summary>What the D&amp;D 5e rules ask of a character.</summary>
public class CheckTests
{
    [Test]
    public void AbilityScoreGoesUpTo20()
    {
        var rules = TestRulebook.Dnd5e();
        var character = new Character(rules.Layer("Base"));
        character.Set("Constitution", 19);

        character.FailedChecks().Should().BeEmpty();

        character.Add(rules.Layer("Dwarf"));

        character.FailedChecks().Should().Equal("Base: Constitution is at most 20");
    }

    [Test]
    public void SecondClassAsksForItsAbilityScores()
    {
        var rules = TestRulebook.Dnd5e();
        var character = new Character(rules.Layer("Base"));
        character.Set("Dexterity", 13);
        character.Set("Wisdom", 12);

        character.Add(rules.Layer("Monk 1"));
        character.FailedChecks().Should().BeEmpty("a class alone asks for no ability score");

        character.Add(rules.Layer("Fighter 1"));
        character.FailedChecks().Should().Equal(
            ["Monk 1: Monk with another class needs Dexterity 13 and Wisdom 13"],
            "Wisdom is 12; the Fighter is fine with Dexterity 13");

        character.Set("Wisdom", 13);
        character.FailedChecks().Should().BeEmpty();
    }

    [Test]
    public void OneShieldAtATime()
    {
        var rules = TestRulebook.Dnd5e();
        var character = new Character(rules.Layer("Base"));

        character.Add(rules.Layer("Shield"));
        character.FailedChecks().Should().BeEmpty();

        character.Add(rules.Layer("Shield"));
        character.FailedChecks().Should().Equal("Shield: One shield at a time");
    }
}
