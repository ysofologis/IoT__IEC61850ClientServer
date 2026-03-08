using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class SampledValuesControlBlock
{
    public string Name { get; set; } = string.Empty;
    public string DatSet { get; set; } = string.Empty;
    public int ConfRev { get; set; }
    public bool GoEna { get; set; } = false;
    public bool OptFlds { get; set; } = false;
    public int SmpMod { get; set; } = 0;
    public int SmpRate { get; set; } = 0;
    public int NoASDU { get; set; } = 0;
    public int MtU { get; set; } = 0;
    public int MtI { get; set; } = 0;
    public int Mult { get; set; } = 0;
    public int DelTime { get; set; } = 0;
    public bool? SynchOp { get; set; }
    public bool? ConfRef { get; set; }
    public bool? RptEna { get; set; }
    public bool? RptIns { get; set; }
    public bool? RptDis { get; set; }
    public bool? RptTm { get; set; }
    public bool? RptTrg { get; set; }
    public bool? RptOpt { get; set; }
    public bool? RptBuf { get; set; }
    public bool? RptSeg { get; set; }
    public bool? RptRec { get; set; }
    public bool? RptEnt { get; set; }
    public bool? RptID { get; set; }
    public bool? RptDat { get; set; }
    public bool? RptQly { get; set; }
    
    public SampledValuesControlBlock(string name, string dataset)
    {
        Name = name;
        DatSet = dataset;
    }
}
