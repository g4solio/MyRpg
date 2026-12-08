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
            .WithMessage("rules, line 3: unknown key 'ad'; expected one of: add, at_least, if.");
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
            .WithMessage("rules, line 3: expected exactly one of: add, at_least.");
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
    public void UnknownLayerListsTheKnownOnes()
    {
        var rules = TestRulebook.Load();

        rules.Invoking(r => r.Layer("Palladin 1"))
            .Should().Throw<KeyNotFoundException>()
            .WithMessage("No layer named 'Palladin 1'. Known layers: *Paladin 1*");
    }
}
