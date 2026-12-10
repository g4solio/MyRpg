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
        var sheet = new Sheet();
        var undefinedReads = new List<string>();
        var passes = 0;
        IReadOnlyList<string> stillChanging;

        do
        {
            var previous = sheet;
            sheet = new Sheet();
            undefinedReads.Clear();

            foreach (var layer in layers)
            foreach (var rule in layer.Rules)
            {
                var reader = new SheetReader(previous);

                foreach (var change in rule.Apply(reader))
                    sheet.Add(change.Value, new Contribution(layer.Source, change.Operation, change.Amount, reader.Reads));

                foreach (var value in reader.UndefinedReads)
                    undefinedReads.Add($"{layer.Source} ({rule}) reads '{value}', which nothing defines.");
            }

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

    // Checks come last: they look at the settled numbers and change none of them.
    private static IReadOnlyList<Check> FailedChecks(IReadOnlyList<Layer> layers, Sheet sheet, List<string> undefinedReads)
    {
        var failed = new List<Check>();

        // A layer that is on the character twice asks its checks once.
        foreach (var check in layers.SelectMany(layer => layer.Checks).Distinct())
        {
            var reader = new SheetReader(sheet);

            if (!check.Holds(reader))
                failed.Add(check);

            foreach (var value in reader.UndefinedReads)
                undefinedReads.Add($"{check.Source} ({check.Name}) reads '{value}', which nothing defines.");
        }

        return failed;
    }
}
