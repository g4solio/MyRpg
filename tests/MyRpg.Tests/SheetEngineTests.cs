namespace MyRpg.Tests;

public class SheetEngineTests
{
    [Test]
    public void EarlierLayerSeesWhatLaterLayerAdds()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Wisdom: 0
              AC: 10
            ---
            name: Monk
            sheet:
              AC: { add: Wisdom }
            ---
            name: Wise
            sheet:
              Wisdom: { add: 2 }
            """);
        var character = new Character(rules.Layer("Base"));

        character.Add(rules.Layer("Monk"));
        character.Add(rules.Layer("Wise"));

        character.Sheet["AC"].Should().Be(12, "the Monk bonus follows Wisdom, even when Wisdom grows afterwards");
    }

    [Test]
    public void RuleAppliesOnlyWhenItsConditionHolds()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Level: 0
              Dexterity: 0
            ---
            name: Late Bloomer
            sheet:
              Dexterity: { add: 2, if: Level >= 2 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Late Bloomer"));

        character.Set("Level", 1);
        character.Sheet["Dexterity"].Should().Be(0, "level 1 is too early");

        character.Set("Level", 2);
        character.Sheet["Dexterity"].Should().Be(2, "level 2 => +2");
    }

    [Test]
    public void ValueExplainsWhereItComesFrom()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Dexterity: 0
              AC: 10 + Dexterity
            ---
            name: Shield
            sheet:
              AC: { add: 2 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Set("Dexterity", 3);
        character.Add(rules.Layer("Shield"));

        var explanation = character.Sheet.Explain("AC");

        explanation.Select(part => (part.Source, part.Amount)).Should().Equal(("Base", 13), ("Shield", 2));
        explanation[0].Reads.Should().Equal("Dexterity");
        character.Sheet.Explain("Dexterity").Select(part => (part.Source, part.Amount))
            .Should().Equal(("Base", 0), ("Player", 3));
    }

    [Test]
    public void AtLeastRaisesAValueThatIsLower()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 0
            ---
            name: Belt of Giant Strength
            sheet:
              Strength: { at_least: 21 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Belt of Giant Strength"));

        character.Set("Strength", 15);
        character.Sheet["Strength"].Should().Be(21, "15 is below the belt's 21");

        character.Set("Strength", 23);
        character.Sheet["Strength"].Should().Be(23, "23 is already above the belt's 21");
    }

    [Test]
    public void AtMostLowersAValueThatIsHigher()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              CriticalOn: 20
            ---
            name: Superior Critical
            sheet:
              CriticalOn: { at_most: 18 }
            ---
            name: Improved Critical
            sheet:
              CriticalOn: { at_most: 19 }
            """);
        var character = new Character(rules.Layer("Base"));

        character.Add(rules.Layer("Improved Critical"));
        character.Sheet["CriticalOn"].Should().Be(19, "20 is above 19");

        character.Add(rules.Layer("Superior Critical"));
        character.Sheet["CriticalOn"].Should().Be(18, "the lowest limit wins: 20, at most 19, at most 18");
    }

    [Test]
    public void AtMostComesAfterAtLeast()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 0
            ---
            name: Curse of Weakness
            sheet:
              Strength: { at_most: 8 }
            ---
            name: Belt of Giant Strength
            sheet:
              Strength: { at_least: 21 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Set("Strength", 15);

        character.Add(rules.Layer("Curse of Weakness"));
        character.Add(rules.Layer("Belt of Giant Strength"));

        character.Sheet["Strength"].Should().Be(8, "15, lifted to 21 by the belt, then held at 8 by the curse");
    }

    [Test]
    public void OperationsKeepTheirOrderWhateverTheLayerOrder()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 0
            ---
            name: Belt of Giant Strength
            sheet:
              Strength: { at_least: 21 }
            ---
            name: Blessing
            sheet:
              Strength: { add: 2 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Set("Strength", 18);

        character.Add(rules.Layer("Belt of Giant Strength"));
        character.Add(rules.Layer("Blessing"));

        character.Sheet["Strength"].Should().Be(21, "18 + 2 = 20, then the belt lifts it to 21; not 21 + 2");
        character.Sheet.Explain("Strength").Select(step => (step.Source, step.Operation, step.Amount))
            .Should().Equal(
                ("Base", Operation.Add, 0),
                ("Player", Operation.Add, 18),
                ("Blessing", Operation.Add, 2),
                ("Belt of Giant Strength", Operation.AtLeast, 21));
    }

    [Test]
    public void ValuesKeepTheOrderTheRulesMentionThem()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 0
              Dexterity: 0
              AC: 10 + Dexterity
            ---
            name: Monk
            sheet:
              Ki: 2
              AC: { add: 1 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Set("Dexterity", 14);
        character.Add(rules.Layer("Monk"));

        character.Sheet.Values.Should().Equal("Strength", "Dexterity", "AC", "Ki");
    }

    [Test]
    public void RuleThatAddsBackWhatItReadsNeverSettles()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Constitution: 0
            ---
            name: Greedy
            sheet:
              Constitution: { add: Constitution + 2 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Greedy"));

        character.Invoking(c => c.Sheet)
            .Should().Throw<SheetDidNotSettleException>()
            .Which.StillChanging.Should().Equal("Constitution");
    }

    [Test]
    public void ReadingAValueNothingDefinesIsAnError()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Dexterity: 0
              AC: 10 + Dexterty
            """);
        var character = new Character(rules.Layer("Base"));

        character.Invoking(c => c.Sheet)
            .Should().Throw<UndefinedValueException>()
            .WithMessage("Base (AC: add 10 + Dexterty) reads 'Dexterty', which nothing defines.");
    }

    [TestCase("flor(Level / 2)", "rules, line 4: 'flor(Level / 2)' cannot be worked out: Function not found. Name: flor")]
    [TestCase("floor()", "rules, line 4: 'floor()' cannot be worked out: *")]
    [TestCase("true + 1", "rules, line 4: 'true + 1' cannot be worked out: *")]
    public void FormulaThatCannotBeWorkedOutIsReportedWithItsLine(string formula, string problem)
    {
        var rules = Rulebook.Parse($"""
            name: Base
            sheet:
              Level: 4
              Luck: {formula}
            """);
        var character = new Character(rules.Layer("Base"));

        character.Invoking(c => c.Sheet).Should().Throw<RuleFileException>().WithMessage(problem);
    }

    [Test]
    public void CheckThatCannotBeWorkedOutIsReportedWithItsLine()
    {
        var rules = Rulebook.Parse("""
            name: Base
            checks:
              Lucky: flor(2) > 1
            """);
        var character = new Character(rules.Layer("Base"));

        character.Invoking(c => c.Sheet)
            .Should().Throw<RuleFileException>()
            .WithMessage("rules, line 3: 'flor(2) > 1' cannot be worked out: Function not found. Name: flor");
    }

    [Test]
    public void CheckThatDoesNotHoldIsListed()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 0
            checks:
              Strength is at most 20: Strength <= 20
            """);
        var character = new Character(rules.Layer("Base"));

        character.Set("Strength", 20);
        character.FailedChecks().Should().BeEmpty("20 is still allowed");

        character.Set("Strength", 22);
        character.Sheet["Strength"].Should().Be(22, "a check stops nothing");
        character.FailedChecks().Should().Equal("Base: Strength is at most 20");
    }

    [Test]
    public void LayerAsksItsChecksOnlyWhileItIsOnTheCharacter()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Classes: 0
            ---
            name: Monk
            sheet:
              Classes: 1
            ---
            name: Rogue
            sheet:
              Classes: 1
            ---
            name: One Class Only
            checks:
              One class only: Classes <= 1
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Monk"));
        character.Add(rules.Layer("Rogue"));

        character.FailedChecks().Should().BeEmpty("no layer of this character asks for one class");

        character.Add(rules.Layer("One Class Only"));
        character.FailedChecks().Should().Equal("One Class Only: One class only");

        character.Remove(rules.Layer("Rogue"));
        character.FailedChecks().Should().BeEmpty();
    }

    [Test]
    public void LayerOnTheCharacterTwiceAsksItsChecksOnce()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Shields: 0
            ---
            name: Shield
            sheet:
              Shields: 1
            checks:
              One shield at a time: Shields <= 1
            """);
        var character = new Character(rules.Layer("Base"));

        character.Add(rules.Layer("Shield"));
        character.Add(rules.Layer("Shield"));

        character.FailedChecks().Should().Equal("Shield: One shield at a time");
    }

    [Test]
    public void CheckReadingAValueNothingDefinesIsAnError()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 0
            checks:
              Strength is at most 20: Strenght <= 20
            """);
        var character = new Character(rules.Layer("Base"));

        character.Invoking(c => c.Sheet)
            .Should().Throw<UndefinedValueException>()
            .WithMessage("Base (Strength is at most 20) reads 'Strenght', which nothing defines.");
    }
}
