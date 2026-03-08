using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Mms;

public class MmsNamedVariableList
{
    public string Name { get; set; } = string.Empty;
    public List<MmsNamedVariable> Variables { get; } = new();
    public int? ConfRev { get; set; }
}

public class MmsDomain
{
    public string Name { get; set; } = string.Empty;
    public List<MmsNamedVariableList> NamedVariableLists { get; } = new();
    public List<MmsNamedVariable> NamedVariables { get; } = new();
}

public class MmsVMD
{
    public string Name { get; set; } = string.Empty;
    public List<MmsDomain> Domains { get; } = new();
    public List<MmsNamedVariableList> NamedVariableLists { get; } = new();
    public List<MmsNamedVariable> NamedVariables { get; } = new();
}
