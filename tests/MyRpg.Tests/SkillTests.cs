namespace MyRpg.Tests;

public class SkillTests
{
    [Test]
    public void AcrobaticsTest()
    {
        var rules = TestRulebook.Load();
        var character = new Character(rules.Layer("Base"));
        character.Set("Dexterity", 15);
        character.Set("Strength", 15);
        character.Add(rules.Layer("Paladin 1"));

        character.Sheet["Acrobatics"].Should().Be(2, "15 => +2");
        character.Sheet["Athletics"].Should().Be(2, "15 => +2");

        character.Set("Dexterity", 16);

        character.Sheet["Acrobatics"].Should().Be(3, "16 => +3");

        character.Set("AcrobaticsProficiency", 1);
        character.Sheet["Acrobatics"].Should().Be(5, "16 => +3 + proficiency");

        character.Set("AthleticsProficiency", 1);
        character.Sheet["Athletics"].Should().Be(4, "15 => +2 + proficiency");

        for (var level = 2; level <= 20; level++)
            character.Add(rules.Layer($"Paladin {level}"));

        character.Sheet["Acrobatics"].Should().Be(9, "16 => +3 + proficiency at level 20");
        character.Sheet["Athletics"].Should().Be(8, "15 => +2 + proficiency at level 20");
    }
}
