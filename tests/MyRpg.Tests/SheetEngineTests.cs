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
}
