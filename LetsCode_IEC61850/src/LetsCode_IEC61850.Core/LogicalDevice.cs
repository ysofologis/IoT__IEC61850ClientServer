using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class LogicalDevice
{
    public string Name { get; set; } = string.Empty;
    public List<LogicalNode> LogicalNodes { get; } = new();
    
    public LogicalDevice(string name)
    {
        Name = name;
    }
    
    public void AddNode(LogicalNode node)
    {
        LogicalNodes.Add(node);
    }
}
