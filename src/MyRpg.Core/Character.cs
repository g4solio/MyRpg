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
    /// Takes off a layer the character got with <see cref="Add"/>: an armor put down, an effect that ended.
    /// The answers to its choices are kept, and count again if the layer comes back.
    /// </summary>
    public void Remove(Layer layer)
    {
        var last = _layers.FindLastIndex(added => added.Name == layer.Name);
        if (last < 0)
            throw new ArgumentException($"The character has no '{layer.Name}' to take off.");

        _layers.RemoveAt(last);
        _sheet = null;
    }

    /// <summary>
    /// Answers a choice. The picked layers join the character right after the layer that asked.
    /// Choosing again replaces the earlier answer.
    /// </summary>
    public void Choose(Choice choice, params Layer[] picks)
    {
        // The question that counts is the one the character's layers ask, not the copy the caller holds.
        var asked = Choices.FirstOrDefault(other => KeyOf(other) == KeyOf(choice))
            ?? throw new ArgumentException($"No layer of the character asks for {choice.Name} of {choice.Source}.");

        if (picks.Length != asked.Pick)
            throw new ArgumentException($"{asked.Source} asks for {asked.Pick} {asked.Name}, not {picks.Length}.");

        var notOffered = picks.FirstOrDefault(pick => !asked.Allows(pick));
        if (notOffered != null)
            throw new ArgumentException($"{asked.Source} does not offer '{notOffered.Name}' for {asked.Name}.");

        // A layer that stacks can be picked as many times as the choice has picks; any other only once.
        var moreThanOnce = picks.Where(pick => !pick.Stacks).GroupBy(pick => pick.Name)
            .FirstOrDefault(same => same.Count() > 1);
        if (moreThanOnce != null)
            throw new ArgumentException(
                $"'{moreThanOnce.Key}' can be picked only once for {asked.Name} of {asked.Source}.");

        var loop = picks.FirstOrDefault(pick => LeadsTo(pick, asked.Source));
        if (loop != null)
            throw new ArgumentException(
                $"{asked.Source} cannot pick '{loop.Name}' for {asked.Name}: it leads back to {asked.Source}.");

        _picks[KeyOf(asked)] = picks.ToList();
        _sheet = null;
    }

    private IEnumerable<Layer> Stack()
    {
        var layers = new[] { _baseRules, EnteredByPlayer() }.Concat(_layers).SelectMany(WithPicks).ToList();
        var waiting = layers.SelectMany(layer => layer.Parts).ToLookup(part => part.Key, part => part.Value);
        // The first class of a character is the class of the first level it got.
        var firstLevel = layers.FirstOrDefault(layer => layer.AsFirstClass != null);

        return layers.SelectMany(WithItsParts);

        // What a class gives as the first one comes right before its level.
        // A part joins right after the layer it waits for. Both come with what was picked for their own choices.
        // ponytail: a part waits for a layer the player added or picked, not for another part
        // nor for a layer picked inside a part. Lay the parts out again until nothing joins if a rule needs that.
        IEnumerable<Layer> WithItsParts(Layer layer)
        {
            IEnumerable<Layer> asFirstClass = ReferenceEquals(layer, firstLevel) ? WithPicks(layer.AsFirstClass!) : [];
            return [.. asFirstClass, layer, .. waiting[layer.Name].SelectMany(WithPicks)];
        }
    }

    // This ends because Choose keeps no answer that leads back to the layer that asked.
    private IEnumerable<Layer> WithPicks(Layer layer) =>
        [layer, .. layer.Choices.SelectMany(Picks).Select(pick => PickedFor(layer, pick)).SelectMany(WithPicks)];

    private static Layer PickedFor(Layer asker, Layer pick) => pick with { AskedBy = asker.Source };

    private bool LeadsTo(Layer layer, string name) =>
        layer.Name == name || layer.Choices.SelectMany(Picks).Any(pick => LeadsTo(pick, name));

    private IEnumerable<Layer> Picks(Choice choice) => _picks.GetValueOrDefault(KeyOf(choice), []);

    private static (string Source, string Name) KeyOf(Choice choice) => (choice.Source, choice.Name);

    private Layer EnteredByPlayer() =>
        new(Player, _entered.Select(entry => new ConstantRule(entry.Key, entry.Value)).ToList());
}
