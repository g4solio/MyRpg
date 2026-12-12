using System.Globalization;
using MyRpg.Core;
using NCalc;

namespace MyRpg.Rules;

/// <summary>
/// A formula from a rule file, like "10 + DexterityMod" or "Level >= 2".
/// It gives a number, a yes or a no, or what a text says in its place.
/// Names are values of the sheet; floor, ceiling, min, max and the like are available.
/// It keeps the file and the line it is written at, to name them when something is wrong with it.
/// </summary>
public class Formula
{
    private readonly string _text;
    private readonly string _file;
    private readonly long _line;

    public Formula(string text, string file, long line)
    {
        _text = text;
        _file = file;
        _line = line;

        if (Parse().HasErrors())
            throw new RuleFileException(file, line, $"'{text}' is not a valid formula.");
    }

    public double Number(SheetReader sheet) => WorkOut(sheet, Convert.ToDouble);

    public bool IsTrue(SheetReader sheet) => WorkOut(sheet, Convert.ToBoolean);

    /// <summary>What the formula gives, as a text shows it: a number, or a word the formula chose.</summary>
    public string Text(SheetReader sheet) => WorkOut(sheet, (result, culture) => Convert.ToString(result, culture) ?? "");

    public override string ToString() => _text;

    // A formula can be read and still fail once it has a sheet: a function that does not exist,
    // a function given too few numbers, a text where a number belongs.
    // Only the formula library runs in here, so whatever it throws is a mistake in the formula.
    private T WorkOut<T>(SheetReader sheet, Func<object?, IFormatProvider, T> read)
    {
        var expression = Parse();
        expression.EvaluateParameter += (name, args) => args.Result = sheet[name];

        try
        {
            return read(expression.Evaluate(), CultureInfo.InvariantCulture);
        }
        catch (Exception problem)
        {
            throw new RuleFileException(_file, _line, $"'{_text}' cannot be worked out: {problem.Message}", problem);
        }
    }

    // Invariant culture, so a rule file means the same on every machine.
    private Expression Parse() =>
        new(_text, ExpressionOptions.IgnoreCaseAtBuiltInFunctions) { CultureInfo = CultureInfo.InvariantCulture };
}
