using MyRpg.Core;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace MyRpg.Rules;

/// <summary>
/// Reads the layers written in a rule file.
/// <code>
/// name: Dwarf
/// sheet:
///   Constitution: { add: 2 }
/// </code>
/// A bare formula is short for "add", so <c>AC: 10 + DexterityMod</c> works too.
/// Besides "add" there is "floor": the value is never lower than this.
/// Any line can carry an "if": <c>Dexterity: { add: 2, if: Level >= 2 }</c>.
/// A class has "levels" instead of "sheet", and every level becomes a layer of its own, like "Paladin 2".
/// Several layers can share one file when separated by "---".
/// </summary>
internal class RuleFile
{
    private const string Condition = "if";

    private static readonly Dictionary<string, Operation> Operations = new()
    {
        ["add"] = Operation.Add,
        ["floor"] = Operation.Floor,
    };

    private readonly string _file;

    private RuleFile(string file)
    {
        _file = file;
    }

    public static IReadOnlyList<Layer> Read(string yaml, string file)
    {
        var reader = new RuleFile(file);
        return reader.Documents(yaml).SelectMany(reader.Layers).ToList();
    }

    private IEnumerable<YamlNode> Documents(string yaml)
    {
        var stream = new YamlStream();
        try
        {
            stream.Load(new StringReader(yaml));
        }
        catch (YamlException problem)
        {
            throw new RuleFileException(_file, problem.Start.Line, problem.Message);
        }

        return stream.Documents.Select(document => document.RootNode);
    }

    private IEnumerable<Layer> Layers(YamlNode document)
    {
        var layer = Mapping(document, "name", "sheet", "levels");
        var name = Text(Required(layer, "name"));
        var hasSheet = layer.Children.TryGetValue("sheet", out var sheet);
        var hasLevels = layer.Children.TryGetValue("levels", out var levels);

        if (hasSheet && hasLevels)
            throw Problem(layer, "use either 'sheet' or 'levels', not both.");

        if (hasLevels)
            return Levels(name, levels!);

        return [new Layer(name, hasSheet ? Rules(sheet!) : [])];
    }

    private IEnumerable<Layer> Levels(string className, YamlNode node)
    {
        var rulesByLevel = Mapping(node).Children.ToDictionary(
            level => LevelNumber(level.Key),
            level => LevelRules(level.Value));

        var topLevel = rulesByLevel.Keys.DefaultIfEmpty().Max();

        // A level the file skips still counts as a level.
        for (var level = 1; level <= topLevel; level++)
        {
            var rules = rulesByLevel.GetValueOrDefault(level, []);
            yield return new Layer($"{className} {level}", [new ConstantRule("Level", 1), .. rules]);
        }
    }

    private int LevelNumber(YamlNode node) =>
        int.TryParse(Text(node), out var level) && level >= 1
            ? level
            : throw Problem(node, "a level must be a number, starting from 1.");

    private IReadOnlyList<IRule> LevelRules(YamlNode node)
    {
        if (node is YamlScalarNode { Value: "" })
            return [];

        var level = Mapping(node, "sheet");
        return level.Children.TryGetValue("sheet", out var sheet) ? Rules(sheet) : [];
    }

    private IReadOnlyList<IRule> Rules(YamlNode sheet) =>
        Mapping(sheet).Children.Select(line => Rule(Text(line.Key), line.Value)).ToList();

    private IRule Rule(string value, YamlNode node)
    {
        if (node is YamlScalarNode)
            return new FormulaRule(value, Operation.Add, Formula(node));

        var options = Mapping(node, [.. Operations.Keys, Condition]);
        var operations = options.Children.Where(option => Operations.ContainsKey(Text(option.Key))).ToList();

        if (operations.Count != 1)
            throw Problem(options, $"expected exactly one of: {string.Join(", ", Operations.Keys)}.");

        var (operation, amount) = operations.Single();
        var condition = options.Children.TryGetValue(Condition, out var formula) ? Formula(formula) : null;

        return new FormulaRule(value, Operations[Text(operation)], Formula(amount), condition);
    }

    private Formula Formula(YamlNode node)
    {
        try
        {
            return new Formula(Text(node));
        }
        catch (FormatException problem)
        {
            throw Problem(node, problem.Message);
        }
    }

    private YamlMappingNode Mapping(YamlNode node, params string[] allowedKeys)
    {
        var mapping = Mapping(node);

        var unknown = mapping.Children.Keys.FirstOrDefault(key => !allowedKeys.Contains(Text(key)));
        if (unknown != null)
            throw Problem(unknown, $"unknown key '{Text(unknown)}'; expected one of: {string.Join(", ", allowedKeys)}.");

        return mapping;
    }

    private YamlMappingNode Mapping(YamlNode node) =>
        node as YamlMappingNode ?? throw Problem(node, "expected 'name: value' lines here.");

    private YamlNode Required(YamlMappingNode mapping, string key) =>
        mapping.Children.TryGetValue(key, out var node) ? node : throw Problem(mapping, $"'{key}' is missing.");

    private string Text(YamlNode node) =>
        node is YamlScalarNode { Value: { Length: > 0 } text } ? text : throw Problem(node, "expected a value here.");

    private RuleFileException Problem(YamlNode node, string problem) => new(_file, node.Start.Line, problem);
}
