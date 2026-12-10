namespace MyRpg.Tests;

public class RuleFileTests
{
    [Test]
    public void UnknownKeyIsReportedWithItsLine()
    {
        var parsing = () => Rulebook.Parse("""
            name: Dwarf
            sheet:
              Constitution: { ad: 2 }
            """);

        parsing.Should().Throw<RuleFileException>()
            .WithMessage("rules, line 3: unknown key 'ad'; expected one of: add, at_least, at_most, if.");
    }

    [Test]
    public void TwoOperationsOnOneLineAreRejected()
    {
        var parsing = () => Rulebook.Parse("""
            name: Belt
            sheet:
              Strength: { add: 2, at_least: 21 }
            """);

        parsing.Should().Throw<RuleFileException>()
            .WithMessage("rules, line 3: expected exactly one of: add, at_least, at_most.");
    }

    [Test]
    public void BrokenFormulaIsReportedWithItsLine()
    {
        var parsing = () => Rulebook.Parse("""
            name: Base
            sheet:
              AC: 10 +
            """);

        parsing.Should().Throw<RuleFileException>()
            .WithMessage("rules, line 3: '10 +' is not a valid formula.");
    }

    [Test]
    public void ClassCountsItsOwnLevels()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Level: 0
            ---
            name: Monk
            levels:
              2:
            ---
            name: Rogue
            levels:
              1:
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Monk 1"));
        character.Add(rules.Layer("Monk 2"));
        character.Add(rules.Layer("Rogue 1"));

        character.Sheet["Level"].Should().Be(3);
        character.Sheet["MonkLevel"].Should().Be(2);
        character.Sheet["RogueLevel"].Should().Be(1);
    }

    [Test]
    public void SheetInsideAClassIsRejected()
    {
        var parsing = () => Rulebook.Parse("""
            name: Monk
            sheet:
              AC: 1
            levels:
              1:
            """);

        parsing.Should().Throw<RuleFileException>()
            .WithMessage(
                "rules, line 1: a class has only 'name', 'as_first_class' and 'levels'; " +
                "everything else goes inside a level.");
    }

    [Test]
    public void OnlyTheFirstClassGivesWhatItHasAsFirstClass()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Level: 0
              HP: 0
            ---
            name: Monk
            as_first_class:
              sheet:
                HP: 3
            levels:
              1:
                sheet:
                  HP: 5 * MonkLevel
            ---
            name: Rogue
            as_first_class:
              sheet:
                HP: 100
            levels:
              2:
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Monk 1"));
        character.Add(rules.Layer("Rogue 1"));
        character.Add(rules.Layer("Rogue 2"));

        character.Sheet["HP"].Should().Be(8, "3 + 5: the Monk came first, so the Rogue's 100 stay out");
        character.Sheet.Explain("HP").Select(step => step.Source)
            .Should().Equal("Base", "Monk as first class", "Monk 1");

        character.Remove(rules.Layer("Monk 1"));

        character.Sheet["HP"].Should().Be(100, "without the Monk, the Rogue is the first class");
    }

    [Test]
    public void AsFirstClassIsOnlyForAClass()
    {
        var parsing = () => Rulebook.Parse("""
            name: Dwarf
            as_first_class:
              sheet:
                HP: 3
            """);

        parsing.Should().Throw<RuleFileException>()
            .WithMessage("rules, line 2: 'as_first_class' is only for a class, next to 'levels'.");
    }

    [Test]
    public void LevelsAndPartsAskChecksToo()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Level: 0
              Wisdom: 0
            ---
            name: Monk
            levels:
              1:
                checks:
                  Monk needs Wisdom 13: Wisdom >= 13
            ---
            name: Way of the Open Hand
            with:
              Monk 1:
                checks:
                  Open Hand needs Wisdom 15: Wisdom >= 15
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Monk 1"));
        character.Add(rules.Layer("Way of the Open Hand"));

        character.Set("Wisdom", 14);

        character.FailedChecks().Should().Equal("Way of the Open Hand with Monk 1: Open Hand needs Wisdom 15");
    }

    [Test]
    public void StacksIsTrueOrFalse()
    {
        var parsing = () => Rulebook.Parse("""
            name: Strength +1
            stacks: twice
            """);

        parsing.Should().Throw<RuleFileException>()
            .WithMessage("rules, line 2: expected true or false here.");
    }

    [Test]
    public void UnknownLayerListsTheKnownOnes()
    {
        var rules = TestRulebook.Load();

        rules.Invoking(r => r.Layer("Palladin 1"))
            .Should().Throw<KeyNotFoundException>()
            .WithMessage("No layer named 'Palladin 1'. Known layers: *Paladin 1*");
    }
}
