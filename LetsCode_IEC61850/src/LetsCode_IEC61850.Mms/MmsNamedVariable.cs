using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Mms;

public class MmsNamedVariable
{
    public string Name { get; set; } = string.Empty;
    public int? TypeId { get; set; }
    public bool IsArray { get; set; }
    public int? ArraySize { get; set; }
    public int? ComponentId { get; set; }
}
