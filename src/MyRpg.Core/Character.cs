namespace MyRpg.Core;

/// <summary>
/// What the player decided: the numbers they entered, the layers they picked and the choices they made.
/// Nothing else is kept; the sheet is always worked out again from these.
/// </summary>
public class Character
{
    /// <summary>The name of the layer that holds the numbers the player typed in, as the steps of a value show it.</summary>
    public const string Player = "Player";

    private readonly Layer _baseRules;
    private readonly OrderedDictionary<string, double> _entered = new();
    private readonly List<Layer> _layers = new();
    private readonly Dictionary<(string Source, string Name), IReadOnlyList<Layer>> _picks = new();
    private Sheet? _sheet;

    public Character(Layer baseRules)
    {
        _baseRules = baseRules;
    }

    public Sheet Sheet => _sheet ??= SheetEngine.Settle(Stack().ToList());

    /// <summary>Every choice the layers ask for, made or not.</summary>
    public IEnumerable<Choice> Choices => Stack().SelectMany(layer => layer.Choices);

    /// <summary>The choices the player has not made yet.</summary>
    public IEnumerable<Choice> OpenChoices => Choices.Where(choice => !_picks.ContainsKey(KeyOf(choice)));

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

    /// <summary>
    /// Answers a choice. The picked layers join the character right after the layer that asked.
    /// Choosing again replaces the earlier answer.
    /// </summary>
    public void Choose(Choice choice, params Layer[] picks)
    {
        if (!Choices.Any(asked => KeyOf(asked) == KeyOf(choice)))
            throw new ArgumentException($"No layer of the character asks for {choice.Name} of {choice.Source}.");

        if (picks.Length != choice.Pick)
            throw new ArgumentException($"{choice.Source} asks for {choice.Pick} {choice.Name}, not {picks.Length}.");

        var notOffered = picks.FirstOrDefault(pick => !choice.Allows(pick));
        if (notOffered != null)
            throw new ArgumentException($"{choice.Source} does not offer '{notOffered.Name}' for {choice.Name}.");

        if (picks.DistinctBy(pick => pick.Name).Count() != picks.Length)
            throw new ArgumentException($"{choice.Source} asks for {choice.Pick} different {choice.Name}.");

        _picks[KeyOf(choice)] = picks;
        _sheet = null;
    }

    private IEnumerable<Layer> Stack() =>
        new[] { _baseRules, EnteredByPlayer() }.Concat(_layers).SelectMany(WithPicks);

    // ponytail: a picked layer that offers itself again would loop forever; no rule does that, so nothing guards it.
    private IEnumerable<Layer> WithPicks(Layer layer) =>
        [layer, .. layer.Choices.SelectMany(Picks).SelectMany(WithPicks)];

    private IEnumerable<Layer> Picks(Choice choice) => _picks.GetValueOrDefault(KeyOf(choice), []);

    private static (string Source, string Name) KeyOf(Choice choice) => (choice.Source, choice.Name);

    private Layer EnteredByPlayer() =>
        new(Player, _entered.Select(entry => new ConstantRule(entry.Key, entry.Value)).ToList());
}
