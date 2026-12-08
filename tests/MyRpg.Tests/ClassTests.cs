namespace MyRpg.Tests;

public class ClassTests
{
    [Test]
    public void Paladin()
    {
        var rules = TestRulebook.Load();
        var character = new Character(rules.Layer("Base"));
        character.Set("Dexterity", 15);

        character.Sheet["AC"].Should().Be(12, "15 => +2, 10 + 2 = 12");

        character.Add(rules.Layer("Paladin 1"));
        character.Sheet["AC"].Should().Be(13, "15 => +2, 10 + 2 = 12 + Paladin");

        character.Set("Dexterity", 16);
        character.Sheet["AC"].Should().Be(14, "16 => +3, 10 + 3 = 13 + Paladin");

        character.Add(rules.Layer("Paladin 2"));
        character.Sheet["Level"].Should().Be(2);
        character.Sheet["AC"].Should().Be(15, "16 => +3, 10 + 3 = 13 + Paladin + Paladin lv2");
    }
}
