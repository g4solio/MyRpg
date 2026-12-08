using MyRpg.Core;

namespace MyRpg.Rules;

/// <summary>One line of a rule file: add a formula to a value, when a condition holds.</summary>
public record FormulaRule(string Value, Formula Amount, Formula? When = null) : IRule
{
    public IEnumerable<Change> Apply(SheetReader sheet)
    {
        if (When != null && !When.IsTrue(sheet))
            return [];

        return [new Change(Value, Amount.Number(sheet))];
    }

    public override string ToString() =>
        When == null ? $"{Value}: add {Amount}" : $"{Value}: add {Amount} when {When}";
}
