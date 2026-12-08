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
/// Besides "add" there is "at_least": the value is never lower than this.
/// Any line can carry an "if": <c>Dexterity: { add: 2, if: Level >= 2 }</c>.
/// Next to "sheet", "features" lists what the layer lets the character do, as <c>Name: description</c>.
/// "choose" lists what the player has to pick, out of other layers:
/// <code>
/// choose:
///   Skills:
///     pick: 2
///     from: [Acrobatics Proficiency, Stealth Proficiency, History Proficiency]
/// </code>
/// A name in "from" is a layer or a whole group of layers; a layer joins a group with <c>group: Skill Proficiency</c>.
/// A class has "levels" instead, and every level becomes a layer of its own, like "Monk 2",
/// with its own "sheet", "features" and "choose". Each level adds 1 to Level and to the class level, like MonkLevel.
/// Several layers can share one file when separated by "---".
/// </summary>
internal class RuleFile
{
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
        var layer = Mapping(document,
            Keywords.Name, Keywords.Group, Keywords.Sheet, Keywords.Features, Keywords.Choose, Keywords.Levels);
        var name = Text(Required(layer, Keywords.Name));

        if (!layer.Children.TryGetValue(Keywords.Levels, out var levels))
            return [ReadLayer(name, layer)];

        if (layer.Children.Count > 2)
            throw Problem(layer, "a class has only 'name' and 'levels'; everything else goes inside a level.");

        return Levels(name, levels);
    }

    private IEnumerable<Layer> Levels(string className, YamlNode node)
    {
        var levels = Mapping(node).Children.ToDictionary(level => Count(level.Key, "a level"), level => level.Value);
        var topLevel = levels.Keys.DefaultIfEmpty().Max();
        var classLevel = className.Replace(" ", "") + "Level";

        // A level the file skips still counts as a level.
        for (var level = 1; level <= topLevel; level++)
        {
            yield return ReadLayer(
                $"{className} {level}",
                LevelContent(levels.GetValueOrDefault(level)),
                new ConstantRule("Level", 1),
                new ConstantRule(classLevel, 1));
        }
    }

    private YamlMappingNode LevelContent(YamlNode? node) =>
        node is null or YamlScalarNode { Value: "" }
            ? new YamlMappingNode()
            : Mapping(node, Keywords.Sheet, Keywords.Features, Keywords.Choose);

    private Layer ReadLayer(string name, YamlMappingNode content, params IRule[] counters)
    {
        var rules = content.Children.TryGetValue(Keywords.Sheet, out var sheet) ? Rules(sheet) : [];

        return new Layer(name, [.. counters, .. rules])
        {
            Features = content.Children.TryGetValue(Keywords.Features, out var features) ? Features(features, name) : [],
            Choices = content.Children.TryGetValue(Keywords.Choose, out var choices) ? Choices(choices, name) : [],
            Group = content.Children.TryGetValue(Keywords.Group, out var group) ? Text(group) : null,
        };
    }

    private IReadOnlyList<Feature> Features(YamlNode features, string source) =>
        Mapping(features).Children
            .Select(line => new Feature(Text(line.Key), Text(line.Value), source))
            .ToList();

    private IReadOnlyList<Choice> Choices(YamlNode choices, string source) =>
        Mapping(choices).Children.Select(line => Choice(Text(line.Key), line.Value, source)).ToList();

    private Choice Choice(string name, YamlNode node, string source)
    {
        var choice = Mapping(node, Keywords.Pick, Keywords.From);
        var pick = Count(Required(choice, Keywords.Pick), "'pick'");

        return new Choice(name, pick, Names(Required(choice, Keywords.From)), source);
    }

    private IReadOnlyList<string> Names(YamlNode node) =>
        node is YamlSequenceNode list ? list.Children.Select(Text).ToList() : [Text(node)];

    private IReadOnlyList<IRule> Rules(YamlNode sheet) =>
        Mapping(sheet).Children.Select(line => Rule(Text(line.Key), line.Value)).ToList();

    private IRule Rule(string value, YamlNode node)
    {
        if (node is YamlScalarNode)
            return new FormulaRule(value, Operation.Add, Formula(node));

        var options = Mapping(node, [.. Keywords.Operations.Keys, Keywords.Condition]);
        var operations = options.Children.Where(option => Keywords.Operations.ContainsKey(Text(option.Key))).ToList();

        if (operations.Count != 1)
            throw Problem(options, $"expected exactly one of: {string.Join(", ", Keywords.Operations.Keys)}.");

        var (operation, amount) = operations.Single();
        var condition = options.Children.TryGetValue(Keywords.Condition, out var formula) ? Formula(formula) : null;

        return new FormulaRule(value, Keywords.Operations[Text(operation)], Formula(amount), condition);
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

    private int Count(YamlNode node, string what) =>
        int.TryParse(Text(node), out var count) && count >= 1
            ? count
            : throw Problem(node, $"{what} must be a number, starting from 1.");

    private string Text(YamlNode node) =>
        node is YamlScalarNode { Value: { Length: > 0 } text } ? text : throw Problem(node, "expected a value here.");

    private RuleFileException Problem(YamlNode node, string problem) => new(_file, node.Start.Line, problem);
}
