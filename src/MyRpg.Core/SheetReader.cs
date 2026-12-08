namespace MyRpg.Core;

/// <summary>
/// What a rule gets to look at: the sheet, read-only.
/// It remembers which values were read, so the sheet can later explain where a number comes from.
/// </summary>
public class SheetReader
{
    private readonly Sheet _sheet;
    private readonly HashSet<string> _reads = new();

    internal SheetReader(Sheet sheet)
    {
        _sheet = sheet;
    }

    public IReadOnlyCollection<string> Reads => _reads;

    internal IEnumerable<string> UndefinedReads => _reads.Where(value => !_sheet.Defines(value));

    /// <summary>A value nothing has defined yet reads as zero.</summary>
    public double this[string value]
    {
        get
        {
            _reads.Add(value);
            return _sheet.ValueOrZero(value);
        }
    }
}
