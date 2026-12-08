namespace MyRpg.Core;

/// <summary>
/// What the player decided: the numbers they entered and the layers they picked.
/// Nothing else is kept; the sheet is always worked out again from these choices.
/// </summary>
public class Character
{
    private readonly Layer _baseRules;
    private readonly OrderedDictionary<string, double> _entered = new();
    private readonly List<Layer> _layers = new();
    private Sheet? _sheet;

    public Character(Layer baseRules)
    {
        _baseRules = baseRules;
    }

    public Sheet Sheet => _sheet ??= SheetEngine.Settle([_baseRules, EnteredByPlayer(), .. _layers]);

    /// <summary>A number the player types in, like an ability score.</summary>
    public void Set(string value, double amount)
    {
        _entered[value] = amount;
        _sheet = null;
    }

    /// <summary>A race, a class level, a feat, an item, in the order the character got them.</summary>
    public void Add(Layer layer)
    {
        _layers.Add(layer);
        _sheet = null;
    }

    private Layer EnteredByPlayer() =>
        new("Player", _entered.Select(entry => new ConstantRule(entry.Key, entry.Value)).ToList(), []);
}
