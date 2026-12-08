namespace MyRpg.Core;

/// <summary>
/// A rule looks at the sheet and says what it adds to it.
/// It must never add back a value it reads ("Constitution = Constitution + 2"):
/// rules are applied again and again until the sheet stops changing, so that would grow forever.
/// </summary>
public interface IRule
{
    IEnumerable<Change> Apply(SheetReader sheet);
}
