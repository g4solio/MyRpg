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

        _rogue.Choose(_rogue.ChoiceNamed("Skills"), _rules.Layer("Stealth Training"), _rules.Layer("Arcana Training"));

        _rogue.Sheet["Stealth"].Should().Be(2);
        _rogue.Sheet["Arcana"].Should().Be(2);
        _rogue.Sheet["History"].Should().Be(0, "not picked");
        _rogue.Sheet.Explain("Stealth").Select(step => step.Source)
            .Should().Equal(["Base", "Rogue: Stealth Training"], "a pick is shown with the layer that asked for it");
        _rogue.OpenChoices.Select(choice => choice.Name).Should().Equal("Hobby");
    }

    [Test]
    public void AnswersComeBackWithALayerThatWasTakenOff()
    {
        _rogue.Choose(_rogue.ChoiceNamed("Hobby"), _rules.Layer("History Training"));

        _rogue.Remove(_rules.Layer("Rogue"));

        _rogue.Sheet["History"].Should().Be(0, "what the Rogue picked leaves with it");
        _rogue.Choices.Should().BeEmpty();

        _rogue.Add(_rules.Layer("Rogue"));

        _rogue.Sheet["History"].Should().Be(2, "the answer was kept");
        _rogue.OpenChoices.Select(choice => choice.Name).Should().Equal("Skills");
    }

    [Test]
    public void GroupOffersEveryLayerInIt()
    {
        _rules.Options(_rogue.ChoiceNamed("Hobby")).Select(layer => layer.Name)
            .Should().Equal("Stealth Training", "Arcana Training", "History Training");

        _rules.Options(_rogue.ChoiceNamed("Skills")).Select(layer => layer.Name)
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
    public void LayerThatStacksCanBePickedManyTimes()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 10
              Dexterity: 10
            ---
            name: Veteran
            choose:
              Training:
                pick: 3
                from: Increase
            ---
            name: Strength +1
            groups: Increase
            stacks: true
            sheet:
              Strength: { add: 1 }
            ---
            name: Dexterity +1
            groups: Increase
            stacks: true
            sheet:
              Dexterity: { add: 1 }
            """);
        var veteran = new Character(rules.Layer("Base"));
        veteran.Add(rules.Layer("Veteran"));
        var training = veteran.Choices.Single();

        var strength = rules.Layer("Strength +1");

        veteran.Choose(training, strength, strength, strength);
        veteran.Sheet["Strength"].Should().Be(13, "10 + 1 + 1 + 1");
        veteran.Sheet.Explain("Strength").Select(step => step.Source)
            .Should().Equal("Base", "Veteran: Strength +1", "Veteran: Strength +1", "Veteran: Strength +1");

        veteran.Choose(training, strength, strength, rules.Layer("Dexterity +1"));
        veteran.Sheet["Strength"].Should().Be(12, "10 + 1 + 1");
        veteran.Sheet["Dexterity"].Should().Be(11, "10 + 1");
    }

    [Test]
    public void LayerThatDoesNotStackIsPickedForOneChoiceOnly()
    {
        var stealth = _rules.Layer("Stealth Training");
        var arcana = _rules.Layer("Arcana Training");
        _rogue.Choose(_rogue.ChoiceNamed("Hobby"), stealth);

        _rogue.Invoking(rogue => rogue.Choose(_rogue.ChoiceNamed("Skills"), stealth, arcana))
            .Should().Throw<ArgumentException>()
            .WithMessage("'Stealth Training' is already picked for Hobby of Rogue.");

        _rogue.Choose(_rogue.ChoiceNamed("Hobby"), stealth);
        _rogue.Sheet["Stealth"].Should().Be(2, "the same choice can be answered again");

        _rogue.Choose(_rogue.ChoiceNamed("Hobby"), _rules.Layer("History Training"));
        _rogue.Choose(_rogue.ChoiceNamed("Skills"), stealth, arcana);
        _rogue.OpenChoices.Should().BeEmpty("the new answer of Hobby let go of Stealth Training");
    }

    [Test]
    public void LayerThatStacksCanBePickedForManyChoices()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Strength: 10
            ---
            name: Veteran
            choose:
              Training:
                pick: 1
                from: Strength +1
            ---
            name: Hero
            choose:
              Gift:
                pick: 1
                from: Strength +1
            ---
            name: Strength +1
            stacks: true
            sheet:
              Strength: { add: 1 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Veteran"));
        character.Add(rules.Layer("Hero"));
        var strength = rules.Layer("Strength +1");

        character.Choose(character.ChoiceNamed("Training"), strength);
        character.Choose(character.ChoiceNamed("Gift"), strength);

        character.Sheet["Strength"].Should().Be(12, "10 + 1 + 1");
    }

    [Test]
    public void LayerAddedByThePlayerIsNoPick()
    {
        var stealth = _rules.Layer("Stealth Training");
        _rogue.Add(stealth);

        _rogue.Choose(_rogue.ChoiceNamed("Hobby"), stealth);

        _rogue.Sheet["Stealth"].Should().Be(4, "only picks go to one choice: a layer the player adds is free");
    }

    [Test]
    public void AnswerThatComesBackHoldingALayerPickedElsewhereIsOpen()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              History: 0
            ---
            name: Rogue
            choose:
              Hobby:
                pick: 1
                from: Training
            ---
            name: Scholar
            choose:
              Study:
                pick: 1
                from: Training
            ---
            name: History Training
            groups: Training
            sheet:
              History: { add: 2 }
            ---
            name: Arcana Training
            groups: Training
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Rogue"));
        character.Add(rules.Layer("Scholar"));
        var history = rules.Layer("History Training");

        character.Choose(character.ChoiceNamed("Hobby"), history);
        character.Remove(rules.Layer("Rogue"));
        character.Choose(character.ChoiceNamed("Study"), history);
        character.Add(rules.Layer("Rogue"));

        character.OpenChoices.Select(choice => choice.Name).Should().Equal(
            ["Study", "Hobby"], "both hold History Training, and the player says which one changes");
        character.Sheet["History"].Should().Be(4, "the picks stay until the player answers again");

        character.Choose(character.ChoiceNamed("Hobby"), rules.Layer("Arcana Training"));
        character.OpenChoices.Should().BeEmpty();
    }

    [Test]
    public void PickCanFollowTheSheet()
    {
        var rules = Prayers("PriestLevel + Wisdom");
        var priest = new Character(rules.Layer("Base"));
        priest.Set("Wisdom", 1);
        priest.Add(rules.Layer("Priest 1"));
        var prayers = priest.OpenChoices.Single();

        priest.PicksAsked(prayers).Should().Be(2, "1 Priest level + 1 Wisdom");
        priest.Choose(prayers, rules.Layer("Bless"), rules.Layer("Light"));
        priest.OpenChoices.Should().BeEmpty();

        priest.Add(rules.Layer("Priest 2"));

        priest.OpenChoices.Select(choice => choice.Name).Should().Equal(["Prayers"], "it asks for one more now");
        priest.PicksAsked(prayers).Should().Be(3);
        priest.Sheet["Blessings"].Should().Be(1, "the earlier picks stay until the player answers again");

        priest.Choose(prayers, rules.Layer("Bless"), rules.Layer("Light"), rules.Layer("Guidance"));
        priest.OpenChoices.Should().BeEmpty();
    }

    [Test]
    public void AnswerWithMorePicksThanAskedStaysUntilTheChoiceIsAnsweredAgain()
    {
        var rules = Prayers("PriestLevel + Wisdom");
        var priest = new Character(rules.Layer("Base"));
        priest.Set("Wisdom", 1);
        priest.Add(rules.Layer("Priest 1"));
        priest.Choose(priest.OpenChoices.Single(), rules.Layer("Bless"), rules.Layer("Light"));

        priest.Set("Wisdom", 0);

        priest.OpenChoices.Should().ContainSingle("it asks for 1 now, and 2 are picked");
        priest.Sheet["Blessings"].Should().Be(1, "nothing the player picked is lost");

        priest.Set("Wisdom", 1);
        priest.OpenChoices.Should().BeEmpty("the answer fits again");
    }

    [Test]
    public void ChoiceThatAsksForNoneIsNotOpen()
    {
        var rules = Prayers("PriestLevel - 1");
        var priest = new Character(rules.Layer("Base"));
        priest.Add(rules.Layer("Priest 1"));

        priest.OpenChoices.Should().BeEmpty("level 1 asks for no prayer");
        priest.Choose(priest.ChoiceNamed("Prayers"));

        priest.Add(rules.Layer("Priest 2"));
        priest.PicksAsked(priest.OpenChoices.Single()).Should().Be(1);
    }

    [TestCase("PriestLevel / 2",
        "Priest 1 asks for 0.5 Prayers: the number of picks must be a whole number, starting from 0.")]
    [TestCase("PriestLevel - 2",
        "Priest 1 asks for -1 Prayers: the number of picks must be a whole number, starting from 0.")]
    public void PickMustBeAWholeNumberFromZero(string pick, string problem)
    {
        var rules = Prayers(pick);
        var priest = new Character(rules.Layer("Base"));
        priest.Add(rules.Layer("Priest 1"));

        priest.Invoking(p => p.OpenChoices.ToList())
            .Should().Throw<InvalidOperationException>().WithMessage(problem);
    }

    [Test]
    public void PickReadingAValueNothingDefinesIsAnError()
    {
        var rules = Prayers("Wisdm");
        var priest = new Character(rules.Layer("Base"));
        priest.Add(rules.Layer("Priest 1"));

        priest.Invoking(p => p.OpenChoices.ToList())
            .Should().Throw<UndefinedValueException>()
            .WithMessage("Priest 1 (Prayers) reads 'Wisdm', which nothing defines.");

        priest.Invoking(p => p.Choose(p.ChoiceNamed("Prayers"), rules.Layer("Bless")))
            .Should().Throw<UndefinedValueException>()
            .WithMessage("Priest 1 (Prayers) reads 'Wisdm', which nothing defines.");
    }

    [Test]
    public void PickThatRaisesItsOwnCountOpensTheChoiceAgain()
    {
        var rules = Prayers("1 + Blessings");
        var priest = new Character(rules.Layer("Base"));
        priest.Add(rules.Layer("Priest 1"));
        var prayers = priest.OpenChoices.Single();

        priest.Choose(prayers, rules.Layer("Bless"));

        priest.PicksAsked(prayers).Should().Be(2, "Bless adds to what the count reads");
        priest.OpenChoices.Should().ContainSingle();

        priest.Choose(prayers, rules.Layer("Bless"), rules.Layer("Light"));
        priest.OpenChoices.Should().BeEmpty();
    }

    [Test]
    public void ChoosingAgainReplacesTheAnswer()
    {
        _rogue.Choose(_rogue.ChoiceNamed("Hobby"), _rules.Layer("History Training"));
        _rogue.Choose(_rogue.ChoiceNamed("Hobby"), _rules.Layer("Stealth Training"));

        _rogue.Sheet["History"].Should().Be(0, "the first answer is gone");
        _rogue.Sheet["Stealth"].Should().Be(2);
    }

    [Test]
    public void WrongPicksAreRejected()
    {
        var skills = _rogue.ChoiceNamed("Skills");
        var stealth = _rules.Layer("Stealth Training");

        _rogue.Invoking(rogue => rogue.Choose(skills, stealth))
            .Should().Throw<ArgumentException>().WithMessage("Rogue asks for 2 Skills, not 1.");

        _rogue.Invoking(rogue => rogue.Choose(skills, stealth, _rules.Layer("History Training")))
            .Should().Throw<ArgumentException>().WithMessage("Rogue does not offer 'History Training' for Skills.");

        _rogue.Invoking(rogue => rogue.Choose(skills, stealth, stealth))
            .Should().Throw<ArgumentException>()
            .WithMessage("'Stealth Training' can be picked only once for Skills of Rogue.");

        new Character(_rules.Layer("Base")).Invoking(nobody => nobody.Choose(skills, stealth, stealth))
            .Should().Throw<ArgumentException>().WithMessage("No layer of the character asks for Skills of Rogue.");
    }

    [Test]
    public void ChangedCopyOfAChoiceDoesNotBendTheRules()
    {
        var stealth = _rules.Layer("Stealth Training");

        _rogue.Invoking(rogue => rogue.Choose(_rogue.ChoiceNamed("Skills") with { Pick = _ => 1 }, stealth))
            .Should().Throw<ArgumentException>().WithMessage("Rogue asks for 2 Skills, not 1.");

        _rogue.Invoking(rogue => rogue.Choose(
                _rogue.ChoiceNamed("Skills") with { From = ["Training"] }, stealth, _rules.Layer("History Training")))
            .Should().Throw<ArgumentException>().WithMessage("Rogue does not offer 'History Training' for Skills.");
    }

    [Test]
    public void AnswerDoesNotFollowTheCallersArray()
    {
        var picks = new[] { _rules.Layer("Stealth Training"), _rules.Layer("Arcana Training") };
        _rogue.Choose(_rogue.ChoiceNamed("Skills"), picks);

        picks[0] = _rules.Layer("History Training");

        _rogue.Sheet["Stealth"].Should().Be(2, "the answer was Stealth when it was given");
        _rogue.Sheet["History"].Should().Be(0);
    }

    [Test]
    public void PickThatLeadsBackToItsAskerIsRejected()
    {
        var rules = Rulebook.Parse("""
            name: Base
            ---
            name: Mirror
            groups: Glass
            choose:
              Reflection:
                pick: 1
                from: Glass
            ---
            name: Window
            groups: Glass
            choose:
              Reflection:
                pick: 1
                from: Glass
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Mirror"));

        character.Invoking(c => c.Choose(c.OpenChoices.Single(), rules.Layer("Mirror")))
            .Should().Throw<ArgumentException>()
            .WithMessage("Mirror cannot pick 'Mirror' for Reflection: it leads back to Mirror.");

        character.Choose(character.OpenChoices.Single(), rules.Layer("Window"));

        character.Invoking(c => c.Choose(c.OpenChoices.Single(), rules.Layer("Mirror")))
            .Should().Throw<ArgumentException>()
            .WithMessage("Window cannot pick 'Mirror' for Reflection: it leads back to Window.");

        character.OpenChoices.Single().Source.Should().Be("Window", "the character still works after the refusals");
    }

    [Test]
    public void PartJoinsWithTheLayerItWaitsFor()
    {
        var rules = Rulebook.Parse("""
            name: Base
            sheet:
              Armor: 0
              Riding: 0
            ---
            name: Knight
            ---
            name: Oath
            sheet:
              Armor: { add: 1 }
            with:
              Knight:
                sheet:
                  Armor: { add: 2 }
                choose:
                  Mount:
                    pick: 1
                    from: Horse
            ---
            name: Horse
            sheet:
              Riding: { add: 5 }
            """);
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Oath"));

        character.Sheet["Armor"].Should().Be(1, "the part waits for Knight");
        character.Choices.Should().BeEmpty("so does its choice");

        character.Add(rules.Layer("Knight"));

        character.Sheet["Armor"].Should().Be(3, "1 + 2 with Knight");
        character.Sheet.Explain("Armor").Select(step => step.Source).Should().Equal("Base", "Oath", "Oath with Knight");

        character.Choose(character.OpenChoices.Single(), rules.Layer("Horse"));
        character.Sheet["Riding"].Should().Be(5);
        character.Sheet.Explain("Riding").Last().Source.Should().Be("Oath with Knight: Horse");
    }

    [Test]
    public void PartThatWaitsForNoLayerIsReportedWhenTheRulesAreRead()
    {
        var parsing = () => Rulebook.Parse("""
            name: Oath
            with:
              Knigth:
                sheet:
                  Armor: { add: 2 }
            """);

        parsing.Should().Throw<ArgumentException>()
            .WithMessage("Oath has a part with 'Knigth', which is no layer.");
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

    // A priest says as many prayers as the formula given for "pick". Bless counts the blessings.
    private static Rulebook Prayers(string pick) => Rulebook.Parse($$"""
        name: Base
        sheet:
          Level: 0
          Wisdom: 0
          Blessings: 0
        ---
        name: Priest
        levels:
          1:
            choose:
              Prayers:
                pick: {{pick}}
                from: Prayer
          2:
        ---
        name: Bless
        groups: Prayer
        sheet:
          Blessings: { add: 1 }
        ---
        name: Light
        groups: Prayer
        ---
        name: Guidance
        groups: Prayer
        """);
}
