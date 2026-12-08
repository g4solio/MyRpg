namespace MyRpg.Tests;

public class StatTests
{
    [Test]
    public void ModifierTest()
    {
        var character = new Character(TestRulebook.Load().Layer("Base"));
        var expectedModifier = -5;

        for (var score = 1; score <= 20; score++)
        {
            if (score % 2 == 0)
                expectedModifier++;

            character.Set("Dexterity", score);

            character.Sheet["DexterityMod"].Should().Be(expectedModifier);
        }
    }

    [Test]
    public void ProficiencyTest()
    {
        var rules = TestRulebook.Load();
        var character = new Character(rules.Layer("Base"));
        character.Add(rules.Layer("Paladin 1"));

        character.Sheet["Proficiency"].Should().Be(2);

        for (var level = 2; level <= 10; level++)
            character.Add(rules.Layer($"Paladin {level}"));

        character.Sheet["Proficiency"].Should().Be(4);
    }
}
