namespace MyRpg.Core;

/// <summary>
/// What a change does to a value.
/// Operations are applied in the order they are listed here, whatever the order of the layers:
/// first every Add, then every AtLeast, then every AtMost.
/// </summary>
public enum Operation
{
    /// <summary>Adds the amount to the value.</summary>
    Add,

    /// <summary>Raises the value to the amount, if it is lower.</summary>
    AtLeast,

    /// <summary>Lowers the value to the amount, if it is higher.</summary>
    AtMost,
}
