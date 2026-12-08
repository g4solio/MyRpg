using MyRpg.Core;

namespace MyRpg.Rules;

/// <summary>Every layer found in a folder of rule files, by name.</summary>
public class Rulebook
{
    private readonly Dictionary<string, Layer> _layers = new();

    private Rulebook()
    {
    }

    /// <summary>Reads every .yml file of the folder and of its subfolders.</summary>
    public static Rulebook Load(string folder)
    {
        var rulebook = new Rulebook();

        foreach (var file in Directory.EnumerateFiles(folder, "*.yml", SearchOption.AllDirectories))
            rulebook.Add(RuleFile.Read(File.ReadAllText(file), Path.GetRelativePath(folder, file)));

        return rulebook;
    }

    /// <summary>Reads rules that are not in a file.</summary>
    public static Rulebook Parse(string yaml)
    {
        var rulebook = new Rulebook();
        rulebook.Add(RuleFile.Read(yaml, "rules"));
        return rulebook;
    }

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
}
