using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace MyRpg.Rules;

/// <summary>
/// What reading a YAML file takes, a rule file or a character file: a mistake names the file and the line.
/// </summary>
internal abstract class YamlFile
{
    private readonly string _file;

    protected YamlFile(string file)
    {
        _file = file;
    }

    protected IEnumerable<YamlNode> Documents(string yaml)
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

    protected YamlMappingNode Mapping(YamlNode node, params string[] allowedKeys)
    {
        var mapping = Mapping(node);

        var unknown = mapping.Children.Keys.FirstOrDefault(key => !allowedKeys.Contains(Text(key)));
        if (unknown != null)
            throw Problem(unknown, $"unknown key '{Text(unknown)}'; expected one of: {string.Join(", ", allowedKeys)}.");

        return mapping;
    }

    protected YamlMappingNode Mapping(YamlNode node) =>
        node as YamlMappingNode ?? throw Problem(node, "expected 'name: value' lines here.");

    protected YamlNode Required(YamlMappingNode mapping, string key) =>
        mapping.Children.TryGetValue(key, out var node) ? node : throw Problem(mapping, $"'{key}' is missing.");

    protected string Text(YamlNode node) =>
        node is YamlScalarNode { Value: { Length: > 0 } text } ? text : throw Problem(node, "expected a value here.");

    protected RuleFileException Problem(YamlNode node, string problem) => new(_file, node.Start.Line, problem);
}
