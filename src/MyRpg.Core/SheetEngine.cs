namespace MyRpg.Core;

/// <summary>
/// Builds a sheet by applying every layer again and again until the numbers stop changing.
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
        IReadOnlyList<string> stillChanging = [];

        for (var pass = 0; pass < MaxPasses; pass++)
        {
            var (next, undefinedReads) = Apply(layers, sheet);

            stillChanging = next.DifferencesWith(sheet).ToList();
            if (stillChanging.Count == 0)
                return undefinedReads.Count == 0 ? next : throw new UndefinedValueException(undefinedReads);

            sheet = next;
        }

        throw new SheetDidNotSettleException(stillChanging, MaxPasses);
    }

    private static (Sheet Sheet, IReadOnlyList<string> UndefinedReads) Apply(IReadOnlyList<Layer> layers, Sheet previous)
    {
        var next = new Sheet();
        var undefinedReads = new List<string>();

        foreach (var layer in layers)
        foreach (var rule in layer.Rules)
        {
            var reader = new SheetReader(previous);

            foreach (var change in rule.Apply(reader))
                next.Add(change.Value, new Contribution(layer.Name, change.Amount, reader.Reads));

            undefinedReads.AddRange(reader.Reads
                .Where(value => !previous.Defines(value))
                .Select(value => $"{layer.Name} ({rule}) reads '{value}', which nothing defines."));
        }

        return (next, undefinedReads);
    }
}
