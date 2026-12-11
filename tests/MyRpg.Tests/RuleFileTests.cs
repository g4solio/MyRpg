using System.Globalization;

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

    [TestCase("0", "rules, line 4: 'pick' must be a number, starting from 1.")]
    [TestCase("1.5", "rules, line 4: 'pick' must be a number, starting from 1.")]
    [TestCase("Level +", "rules, line 4: 'Level +' is not a valid formula.")]
    public void PickIsCheckedWhenTheRulesAreRead(string pick, string problem)
    {
        var parsing = () => Rulebook.Parse($"""
            name: Rogue
            choose:
              Skills:
                pick: {pick}
                from: Stealth Training
            """);

        parsing.Should().Throw<RuleFileException>().WithMessage(problem);
    }

    [Test]
    public void NumberIsReadTheSameOnEveryMachine()
    {
        var machine = CultureInfo.CurrentCulture;
        var withAnotherPlusSign = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        withAnotherPlusSign.NumberFormat.PositiveSign = "plus";
        CultureInfo.CurrentCulture = withAnotherPlusSign;

        try
        {
            var rules = Rulebook.Parse("""
                name: Rogue
                choose:
                  Skills:
                    pick: +2
                    from: Stealth Training
                ---
                name: Stealth Training
                """);
            var rogue = new Character(rules.Layer("Rogue"));

            rogue.PicksAsked(rogue.ChoiceNamed("Skills")).Should().Be(2);
        }
        finally
        {
            CultureInfo.CurrentCulture = machine;
        }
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
            .WithMessage("rules, line 1: a class has only 'name' and 'levels'; everything else goes inside a level.");
    }

    [TestCase("1", "rules, line 5: Duplicate key 1", Description = "YAML itself refuses one key twice")]
    [TestCase("01", "rules, line 5: level 1 is written twice.")]
    public void LevelWrittenTwiceIsReportedWithItsLine(string again, string problem)
    {
        var parsing = () => Rulebook.Parse($"""
            name: Monk
            levels:
              1:
              2:
              {again}:
            """);

        parsing.Should().Throw<RuleFileException>().WithMessage(problem);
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
    public void TwoLayersWithOneNameAreRejected()
    {
        var parsing = () => Rulebook.Parse("""
            name: Monk 1
            ---
            name: Monk
            levels:
              1:
            """);

        parsing.Should().Throw<ArgumentException>().WithMessage("Two layers are named 'Monk 1'.");
    }

    [Test]
    public void UnknownLayerListsTheKnownOnes()
    {
        var rules = TestRulebook.Load();

        rules.Invoking(r => r.Layer("Palladin 1"))
            .Should().Throw<KeyNotFoundException>()
            .WithMessage("No layer named 'Palladin 1'. Known layers: *Paladin 1*");
    }

    [Test]
    public void FileNamedYamlIsReadLikeOneNamedYml()
    {
        var folder = Directory.CreateTempSubdirectory().FullName;

        try
        {
            File.WriteAllText(Path.Combine(folder, "base.yml"), "name: Base");
            File.WriteAllText(Path.Combine(folder, "dwarf.yaml"), "name: Dwarf");
            File.WriteAllText(Path.Combine(folder, "notes.txt"), "not rules");

            var rules = Rulebook.Load(folder);

            rules.Layer("Base").Name.Should().Be("Base");
            rules.Layer("Dwarf").Name.Should().Be("Dwarf");
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
