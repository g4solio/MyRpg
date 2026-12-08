using System.Globalization;
using MyRpg.Core;
using NCalc;

namespace MyRpg.Rules;

/// <summary>
/// A formula from a rule file, like "10 + DexterityMod" or "Level >= 2".
/// Names are values of the sheet; floor, ceiling, min, max and the like are available.
/// </summary>
public class Formula
{
    private readonly string _text;

    public Formula(string text)
    {
        _text = text;

        if (Parse().HasErrors())
            throw new FormatException($"'{text}' is not a valid formula.");
    }

    public double Number(SheetReader sheet) => Convert.ToDouble(Evaluate(sheet), CultureInfo.InvariantCulture);

    public bool IsTrue(SheetReader sheet) => Convert.ToBoolean(Evaluate(sheet), CultureInfo.InvariantCulture);

    public override string ToString() => _text;

    private object? Evaluate(SheetReader sheet)
    {
        var expression = Parse();
        expression.EvaluateParameter += (name, args) => args.Result = sheet[name];
        return expression.Evaluate();
    }

    // Invariant culture, so a rule file means the same on every machine.
    private Expression Parse() =>
        new(_text, ExpressionOptions.IgnoreCaseAtBuiltInFunctions) { CultureInfo = CultureInfo.InvariantCulture };
}
