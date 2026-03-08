using System;

namespace LetsCode_IEC61850.Core;

public class DataAttribute
{
    public string Name { get; set; } = string.Empty;
    public FunctionalConstraint FC { get; set; }
    public Type Type { get; set; } = typeof(object);
    public object? Value { get; set; }
    public bool IsOptional { get; set; }
    public string? Description { get; set; }
}
