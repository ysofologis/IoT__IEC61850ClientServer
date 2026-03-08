using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class GoCBAttribute
{
    public string Name { get; set; } = string.Empty;
    public object? Value { get; set; }
}

public class GoooseControlBlock
{
    public string Name { get; set; } = string.Empty;
    public string DatSet { get; set; } = string.Empty;
    public string? GoID { get; set; }
    public int ConfRev { get; set; }
    public bool NdsCom { get; set; } = false;
    public int MinTime { get; set; } = 2;
    public int MaxTime { get; set; } = 500;
    public bool GoEna { get; set; } = false;
    public List<GoCBAttribute> Attributes { get; } = new();
    
    public GoooseControlBlock(string name, string dataset)
    {
        Name = name;
        DatSet = dataset;
        
        Attributes.Add(new GoCBAttribute { Name = "goEna", Value = GoEna });
        Attributes.Add(new GoCBAttribute { Name = "goID", Value = GoID });
        Attributes.Add(new GoCBAttribute { Name = "datSet", Value = dataset });
        Attributes.Add(new GoCBAttribute { Name = "confRev", Value = ConfRev });
        Attributes.Add(new GoCBAttribute { Name = "ndsCom", Value = NdsCom });
        Attributes.Add(new GoCBAttribute { Name = "minTime", Value = MinTime });
        Attributes.Add(new GoCBAttribute { Name = "maxTime", Value = MaxTime });
    }
}
