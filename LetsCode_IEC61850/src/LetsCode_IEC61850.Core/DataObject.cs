using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class DataObject
{
    public string Name { get; set; } = string.Empty;
    public List<DataAttribute> DataAttributes { get; } = new();
    public List<DataObject> SubDataObjects { get; } = new();
}
