using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class SgcbAttribute
{
    public string Name { get; set; } = string.Empty;
    public int? NumOfSGs { get; set; }
    public int? ActSG { get; set; }
    public int? EditSG { get; set; }
    public int? ResvTms { get; set; }
    public bool? CNF { get; set; }
    public bool? CNFEdit { get; set; }
}

public class SettingGroupControlBlock
{
    public string Name { get; set; } = "SGCB";
    public List<SgcbAttribute> Attributes { get; } = new();
    public int ConfRev { get; set; }
    
    public SettingGroupControlBlock()
    {
        Attributes.Add(new SgcbAttribute { Name = "numOfSGs", NumOfSGs = 1 });
        Attributes.Add(new SgcbAttribute { Name = "actSG", ActSG = 1 });
        Attributes.Add(new SgcbAttribute { Name = "editSG", EditSG = 1 });
        Attributes.Add(new SgcbAttribute { Name = "resvTms", ResvTms = 0 });
        Attributes.Add(new SgcbAttribute { Name = "CNF", CNF = true });
        Attributes.Add(new SgcbAttribute { Name = "CNFEdit", CNFEdit = false });
    }
}
