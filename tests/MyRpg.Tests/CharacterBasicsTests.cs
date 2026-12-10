namespace MyRpg.Tests;

public class CharacterBasicsTests
{
    private Rulebook _rules = null!;
    private Character _character = null!;

    [SetUp]
    public void SetUp()
    {
        _rules = TestRulebook.Load();
        _character = new Character(_rules.Layer("Base"));
    }

    [Test]
    public void ArmorClassTest()
    {
        _character.Set("Dexterity", 15);

        _character.Sheet["Dexterity"].Should().Be(15);
        _character.Sheet["AC"].Should().Be(12, "15 => +2, 10 + 2 = 12");
    }

    [Test]
    public void HealthTest()
    {
        _character.Set("Constitution", 9);

        _character.Sheet["HP"].Should().Be(9, "9 => -1, 10 - 1 = 9");

        _character.Add(_rules.Layer("Dwarf"));

        _character.Sheet["HP"].Should().Be(10, "Dwarf => Const + 2 = 11, 11 => + 0, 10 + 0 = 10");
    }

    [Test]
    public void LayerCanBeTakenOff()
    {
        _character.Set("Constitution", 9);
        _character.Add(_rules.Layer("Dwarf"));

        _character.Remove(_rules.Layer("Dwarf"));

        _character.Sheet["HP"].Should().Be(9, "without the Dwarf: 9 => -1, 10 - 1 = 9");
    }

    [Test]
    public void LayerTheCharacterDoesNotHaveCannotBeTakenOff()
    {
        var takingOff = () => _character.Remove(_rules.Layer("Dwarf"));

        takingOff.Should().Throw<ArgumentException>().WithMessage("The character has no 'Dwarf' to take off.");
    }

    [Test]
    public void DwarfPaladinTest()
    {
        _character.Set("Constitution", 9);
        _character.Set("Dexterity", 9);

        _character.Sheet["HP"].Should().Be(9, "9 => -1, 10 - 1 = 9");

        _character.Add(_rules.Layer("Dwarf"));

        _character.Sheet["HP"].Should().Be(10, "Dwarf => Const + 2 = 11, 11 => + 0, 10 + 0 = 10");
        _character.Sheet["AC"].Should().Be(9, "9 => -1, 10 - 1 = 9");

        _character.Add(_rules.Layer("Paladin 1"));

        _character.Sheet["AC"].Should().Be(10, "9 + Paladin");
    }
}
