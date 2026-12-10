namespace MyRpg.Tests;

public class ChoiceTests
{
    private Rulebook _rules = null!;
    private Character _rogue = null!;

    [SetUp]
    public void Rogue()
    {
        _rules = Rulebook.Parse("""
            name: Base
            sheet:
              Stealth: 0
              Arcana: 0
              History: 0
            ---
            name: Rogue
            choose:
              Skills:
                pick: 2
                from: [Stealth Training, Arcana Training]
              Hobby:
                pick: 1
                from: Training
            ---
            name: Stealth Training
            groups: Training
            sheet:
              Stealth: { add: 2 }
            ---
            name: Arcana Training
            groups: Training
            sheet:
              Arcana: { add: 2 }
            ---
            name: History Training
            groups: Training
            sheet:
              History: { add: 2 }
            """);
        _rogue = new Character(_rules.Layer("Base"));
        _rogue.Add(_rules.Layer("Rogue"));
    }

    [Test]
    public void PickedLayersJoinTheCharacter()
    {
        _rogue.OpenChoices.Select(choice => choice.Name).Should().Equal("Skills", "Hobby");

        _rogue.Choose(Choice("Skills"), _rules.Layer("Stealth Training"), _rules.Layer("Arcana Training"));

        _rogue.Sheet["Stealth"].Should().Be(2);
        _rogue.Sheet["Arcana"].Should().Be(2);
        _rogue.Sheet["History"].Should().Be(0, "not picked");
        _rogue.Sheet.Explain("Stealth").Select(step => step.Source).Should().Equal("Base", "Stealth Training");
        _rogue.OpenChoices.Select(choice => choice.Name).Should().Equal("Hobby");
    }

    [Test]
    public void GroupOffersEveryLayerInIt()
    {
        _rules.Options(Choice("Hobby")).Select(layer => layer.Name)
            .Should().Equal("Stealth Training", "Arcana Training", "History Training");

        _rules.Options(Choice("Skills")).Select(layer => layer.Name)
            .Should().Equal("Stealth Training", "Arcana Training");
    }

    [Test]
    public void LayerCanBeInManyGroups()
    {
        var rules = Rulebook.Parse("""
            name: Wizard
            choose:
              Spell:
                pick: 1
                from: Wizard Spell
            ---
            name: Sorcerer
            choose:
              Spell:
                pick: 1
                from: Sorcerer Spell
            ---
            name: Fire Bolt
            groups: [Wizard Spell, Sorcerer Spell]
            ---
            name: Mending
            groups: Wizard Spell
            """);

        Offered("Wizard").Should().Equal("Fire Bolt", "Mending");
        Offered("Sorcerer").Should().Equal("Fire Bolt");

        IEnumerable<string> Offered(string layer) =>
            rules.Options(rules.Layer(layer).Choices.Single()).Select(option => option.Name);
    }

    [Test]
    public void ChoosingAgainReplacesTheAnswer()
    {
        _rogue.Choose(Choice("Hobby"), _rules.Layer("History Training"));
        _rogue.Choose(Choice("Hobby"), _rules.Layer("Stealth Training"));

        _rogue.Sheet["History"].Should().Be(0, "the first answer is gone");
        _rogue.Sheet["Stealth"].Should().Be(2);
    }

    [Test]
    public void WrongPicksAreRejected()
    {
        var skills = Choice("Skills");
        var stealth = _rules.Layer("Stealth Training");

        _rogue.Invoking(rogue => rogue.Choose(skills, stealth))
            .Should().Throw<ArgumentException>().WithMessage("Rogue asks for 2 Skills, not 1.");

        _rogue.Invoking(rogue => rogue.Choose(skills, stealth, _rules.Layer("History Training")))
            .Should().Throw<ArgumentException>().WithMessage("Rogue does not offer 'History Training' for Skills.");

        _rogue.Invoking(rogue => rogue.Choose(skills, stealth, stealth))
            .Should().Throw<ArgumentException>().WithMessage("Rogue asks for 2 different Skills.");

        new Character(_rules.Layer("Base")).Invoking(nobody => nobody.Choose(skills, stealth, stealth))
            .Should().Throw<ArgumentException>().WithMessage("No layer of the character asks for Skills of Rogue.");
    }

    [Test]
    public void PickedLayerCanAskItsOwnChoice()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Stealth: 0
            ---
            name: Human
            choose:
              Feat:
                pick: 1
                from: Skilled
            ---
            name: Skilled
            choose:
              Skill:
                pick: 1
                from: Stealth Training
            ---
            name: Stealth Training
            sheet:
              Stealth: { add: 2 }
            """);
        var human = new Character(rules.Layer("Base"));
        human.Add(rules.Layer("Human"));

        human.Choose(human.OpenChoices.Single(), rules.Layer("Skilled"));
        human.OpenChoices.Single().Name.Should().Be("Skill", "the feat asks its own question");

        human.Choose(human.OpenChoices.Single(), rules.Layer("Stealth Training"));
        human.Sheet["Stealth"].Should().Be(2);
        human.OpenChoices.Should().BeEmpty();
    }

    [Test]
    public void UnknownOptionIsReportedWhenTheRulesAreRead()
    {
        var parsing = () => Rulebook.Parse("""
            name: Rogue
            choose:
              Skills:
                pick: 1
                from: [Stelth Training]
            ---
            name: Stealth Training
            sheet:
              Stealth: { add: 2 }
            """);

        parsing.Should().Throw<ArgumentException>()
            .WithMessage("Rogue offers 'Stelth Training' for Skills, which is no layer and no group.");
    }

    private Choice Choice(string name) => _rogue.Choices.Single(choice => choice.Name == name);
}
