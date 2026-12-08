namespace MyRpg.Core;

/// <summary>What a rule wants done to one value of the sheet, like "add 1 to AC".</summary>
public record Change(string Value, Operation Operation, double Amount);
