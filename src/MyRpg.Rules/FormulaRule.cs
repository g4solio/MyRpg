using MyRpg.Core;

namespace MyRpg.Rules;

/// <summary>One line of a rule file: apply a formula to a value, if a condition holds.</summary>
public record FormulaRule(string Value, Operation Operation, Formula Amount, Formula? Condition = null) : IRule
{
    public IEnumerable<Change> Apply(SheetReader sheet)
    {
        if (Condition != null && !Condition.IsTrue(sheet))
            return [];

        return [new Change(Value, Operation, Amount.Number(sheet))];
    }

    public override string ToString()
    {
        var rule = $"{Value}: {Keywords.Of(Operation)} {Amount}";
        return Condition == null ? rule : $"{rule} {Keywords.Condition} {Condition}";
    }
}
