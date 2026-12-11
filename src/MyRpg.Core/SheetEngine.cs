namespace MyRpg.Core;

/// <summary>
/// Builds a sheet by asking every rule again and again until the numbers stop changing.
/// Each pass reads the sheet of the pass before, so a layer sees what any other layer adds,
/// whatever their order.
/// </summary>
public static class SheetEngine
{
    // ponytail: a pass only sees the pass before, so a chain of N dependent values takes N passes.
    // Evaluate in dependency order if a rulebook ever gets deeper than this.
    private const int MaxPasses = 20;

    public static Sheet Settle(IReadOnlyList<Layer> layers)
    {
        // What the rules of the last pass read that nothing defines, then what the checks read.
        var undefinedReads = new List<string>();
        var sheet = new Sheet();
        var passes = 0;
        IReadOnlyList<string> stillChanging;

        do
        {
            var previous = sheet;
            undefinedReads.Clear();
            sheet = Pass(layers, previous, undefinedReads);
            stillChanging = sheet.DifferencesWith(previous).ToList();

            if (stillChanging.Count > 0 && ++passes == MaxPasses)
                throw new SheetDidNotSettleException(stillChanging, MaxPasses);
        }
        // One unchanged pass is enough: a rule gives the same answer for the same sheet,
        // so every pass after it would be identical.
        while (stillChanging.Count > 0);

        sheet.FailedChecks = FailedChecks(layers, sheet, undefinedReads);

        if (undefinedReads.Count > 0)
            throw new UndefinedValueException(undefinedReads);

        sheet.Features = layers.SelectMany(layer => layer.Features).ToList();
        return sheet;
    }

    // Every rule reads the sheet of the pass before, and the next sheet is built from the changes they answer.
    // What a rule reads that nothing defines goes to undefinedReads.
    private static Sheet Pass(IReadOnlyList<Layer> layers, Sheet previous, List<string> undefinedReads)
    {
        var sheet = new Sheet();

        foreach (var layer in layers)
        foreach (var rule in layer.Rules)
        {
            var reader = new SheetReader(previous);

            foreach (var change in rule.Apply(reader))
                sheet.Add(change.Value, new Contribution(layer.Source, change.Operation, change.Amount, reader.Reads));

            undefinedReads.AddRange(reader.UndefinedReads(layer.Source, rule));
        }

        return sheet;
    }

    // Checks come last: they look at the settled numbers and change none of them.
    // What a check reads that nothing defines goes to undefinedReads too.
    private static IReadOnlyList<Check> FailedChecks(IReadOnlyList<Layer> layers, Sheet sheet, List<string> undefinedReads)
    {
        var failed = new List<Check>();

        // A layer that is on the character twice asks its checks once.
        foreach (var check in layers.SelectMany(layer => layer.Checks).Distinct())
        {
            var reader = new SheetReader(sheet);

            if (!check.Holds(reader))
                failed.Add(check);

            undefinedReads.AddRange(reader.UndefinedReads(check.Source, check.Name));
        }

        return failed;
    }
}
