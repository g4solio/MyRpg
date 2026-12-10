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
/// Everything a rule file can say is described in docs/rule-files.md.
/// </summary>
internal class RuleFile
{
    private static readonly string[] ClassKeys = [Keywords.Name, Keywords.AsFirstClass, Keywords.Levels];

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
            Keywords.Name, Keywords.Groups, Keywords.Stacks,
            Keywords.Sheet, Keywords.Features, Keywords.Checks, Keywords.Choose, Keywords.With,
            Keywords.AsFirstClass, Keywords.Levels);
        var name = Text(Required(layer, Keywords.Name));

        if (layer.Children.ContainsKey(Keywords.Levels))
            return Class(name, layer);

        var misplaced = layer.Children.Keys.FirstOrDefault(key => Text(key) == Keywords.AsFirstClass);
        if (misplaced != null)
            throw Problem(misplaced, $"'{Keywords.AsFirstClass}' is only for a class, next to '{Keywords.Levels}'.");

        return [ReadLayer(name, layer)];
    }

    private IEnumerable<Layer> Class(string name, YamlMappingNode content)
    {
        if (content.Children.Keys.Any(key => !ClassKeys.Contains(Text(key))))
            throw Problem(content,
                $"a class has only '{Keywords.Name}', '{Keywords.AsFirstClass}' and '{Keywords.Levels}'; " +
                "everything else goes inside a level.");

        // "Monk as first class": the keyword, in words.
        var asFirstClass = content.Children.TryGetValue(Keywords.AsFirstClass, out var part)
            ? ReadLayer($"{name} {Keywords.AsFirstClass.Replace('_', ' ')}", PartContent(part))
            : null;

        return Levels(name, content.Children[Keywords.Levels], asFirstClass);
    }

    private IEnumerable<Layer> Levels(string className, YamlNode node, Layer? asFirstClass)
    {
        var levels = Mapping(node).Children.ToDictionary(level => Count(level.Key, "a level"), level => level.Value);
        var topLevel = levels.Keys.DefaultIfEmpty().Max();
        var classLevel = className.Replace(" ", "") + Keywords.Level;

        // A level the file skips still counts as a level.
        for (var level = 1; level <= topLevel; level++)
        {
            var layer = ReadLayer(
                $"{className} {level}",
                PartContent(levels.GetValueOrDefault(level)),
                new ConstantRule(Keywords.Level, 1),
                new ConstantRule(classLevel, 1));

            yield return level == 1 ? layer with { AsFirstClass = asFirstClass } : layer;
        }
    }

    private IReadOnlyDictionary<string, Layer> Parts(YamlNode parts, string name) =>
        Mapping(parts).Children.ToDictionary(
            part => Text(part.Key),
            part => ReadLayer($"{name} {Keywords.With} {Text(part.Key)}", PartContent(part.Value)));

    // A level of a class, what it gives as the first class and a part of a layer hold the same things.
    private YamlMappingNode PartContent(YamlNode? node) =>
        node is null or YamlScalarNode { Value: "" }
            ? new YamlMappingNode()
            : Mapping(node, Keywords.Sheet, Keywords.Features, Keywords.Checks, Keywords.Choose);

    private Layer ReadLayer(string name, YamlMappingNode content, params IRule[] counters)
    {
        var rules = content.Children.TryGetValue(Keywords.Sheet, out var sheet) ? Rules(sheet) : [];

        return new Layer(name, [.. counters, .. rules])
        {
            Features = content.Children.TryGetValue(Keywords.Features, out var features) ? Features(features, name) : [],
            Checks = content.Children.TryGetValue(Keywords.Checks, out var checks) ? Checks(checks, name) : [],
            Choices = content.Children.TryGetValue(Keywords.Choose, out var choices) ? Choices(choices, name) : [],
            Groups = content.Children.TryGetValue(Keywords.Groups, out var groups) ? Names(groups) : [],
            Stacks = content.Children.TryGetValue(Keywords.Stacks, out var stacks) && TrueOrFalse(stacks),
            Parts = content.Children.TryGetValue(Keywords.With, out var parts)
                ? Parts(parts, name)
                : new Dictionary<string, Layer>(),
        };
    }

    private IReadOnlyList<Feature> Features(YamlNode features, string source) =>
        Mapping(features).Children
            .Select(line => new Feature(Text(line.Key), Text(line.Value), source))
            .ToList();

    private IReadOnlyList<Check> Checks(YamlNode checks, string source) =>
        Mapping(checks).Children
            .Select(line => new Check(Text(line.Key), Formula(line.Value).IsTrue, source))
            .ToList();

    private IReadOnlyList<Choice> Choices(YamlNode choices, string source) =>
        Mapping(choices).Children.Select(line => Choice(Text(line.Key), line.Value, source)).ToList();

    private Choice Choice(string name, YamlNode node, string source)
    {
        var choice = Mapping(node, Keywords.Pick, Keywords.From);
        var pick = Count(Required(choice, Keywords.Pick), $"'{Keywords.Pick}'");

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

    private bool TrueOrFalse(YamlNode node) =>
        bool.TryParse(Text(node), out var answer) ? answer : throw Problem(node, "expected true or false here.");

    private int Count(YamlNode node, string what) =>
        int.TryParse(Text(node), out var count) && count >= 1
            ? count
            : throw Problem(node, $"{what} must be a number, starting from 1.");

    private string Text(YamlNode node) =>
        node is YamlScalarNode { Value: { Length: > 0 } text } ? text : throw Problem(node, "expected a value here.");

    private RuleFileException Problem(YamlNode node, string problem) => new(_file, node.Start.Line, problem);
}
