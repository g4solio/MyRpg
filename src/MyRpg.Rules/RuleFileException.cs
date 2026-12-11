namespace MyRpg.Rules;

/// <summary>Something is wrong in a rule file or in a character file; the message says where.</summary>
public class RuleFileException : Exception
{
    public RuleFileException(string file, long line, string problem, Exception? cause = null)
        : base($"{file}, line {line}: {problem}", cause)
    {
    }
}
