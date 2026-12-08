namespace MyRpg.Core;

/// <summary>What a rule adds to one value of the sheet, like "+1 to AC".</summary>
public record Change(string Value, double Amount);
