using MyRpg.Core;

namespace MyRpg.Rules;

/// <summary>Every layer found in a folder of rule files, by name.</summary>
public class Rulebook
{
    private const string RuleFiles = "*.yml";

    // What a mistake names as its file when the rules were not read from one.
    private const string NoFile = "rules";

    private readonly Dictionary<string, Layer> _layers = new();

    private Rulebook()
    {
    }

    /// <summary>Reads every .yml file of the folder and of its subfolders.</summary>
    public static Rulebook Load(string folder)
    {
        var rulebook = new Rulebook();

        foreach (var file in Directory.EnumerateFiles(folder, RuleFiles, SearchOption.AllDirectories))
            rulebook.Add(RuleFile.Read(File.ReadAllText(file), Path.GetRelativePath(folder, file)));

        rulebook.CheckNames();
        return rulebook;
    }

    /// <summary>Reads rules that are not in a file.</summary>
    public static Rulebook Parse(string yaml)
    {
        var rulebook = new Rulebook();
        rulebook.Add(RuleFile.Read(yaml, NoFile));
        rulebook.CheckNames();
        return rulebook;
    }

    /// <summary>The layers a choice offers.</summary>
    public IEnumerable<Layer> Options(Choice choice) => _layers.Values.Where(choice.Allows);

    public Layer Layer(string name) =>
        _layers.TryGetValue(name, out var layer)
            ? layer
            : throw new KeyNotFoundException(
                $"No layer named '{name}'. Known layers: {string.Join(", ", _layers.Keys)}.");

    private void Add(IEnumerable<Layer> layers)
    {
        foreach (var layer in layers)
            if (!_layers.TryAdd(layer.Name, layer))
                throw new ArgumentException($"Two layers are named '{layer.Name}'.");
    }

    // A layer can name layers of another file, so this waits until every file is read.
    private void CheckNames()
    {
        var known = _layers.Values.SelectMany(layer => layer.Groups.Prepend(layer.Name)).ToHashSet();

        foreach (var layer in _layers.Values)
        foreach (var name in layer.Parts.Keys.Where(name => !_layers.ContainsKey(name)))
            throw new ArgumentException($"{layer.Name} has a part with '{name}', which is no layer.");

        foreach (var choice in _layers.Values.SelectMany(WithParts).SelectMany(layer => layer.Choices))
        foreach (var name in choice.From.Where(name => !known.Contains(name)))
            throw new ArgumentException(
                $"{choice.Source} offers '{name}' for {choice.Name}, which is no layer and no group.");
    }

    private static IEnumerable<Layer> WithParts(Layer layer) =>
        [layer, .. layer.Parts.Values, .. layer.AsFirstClass is { } asFirstClass ? WithParts(asFirstClass) : []];
}
