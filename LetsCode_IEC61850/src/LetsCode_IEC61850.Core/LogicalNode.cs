using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class LogicalNode
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public List<DataObject> DataObjects { get; } = new();
    
    public string GetFullName()
    {
        return string.IsNullOrEmpty(Prefix) ? Name : $"{Prefix}{Name}";
    }
    
    public string GetFullPath(string logicalDevice)
    {
        return $"{logicalDevice}/{GetFullName()}";
    }
}
