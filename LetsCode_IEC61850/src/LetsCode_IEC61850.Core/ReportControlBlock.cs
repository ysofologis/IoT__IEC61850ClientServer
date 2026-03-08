using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public enum TriggerOptions
{
    DataChanged = 1,
    QualityChanged = 2,
    DataUpdate = 4,
    Integrit = 8,
    GI = 16,
    PdData = 32,
    Ini = 64
}

public abstract class ReportControlBlock
{
    public string Name { get; set; } = string.Empty;
    public string DatSet { get; set; } = string.Empty;
    public int ConfRev { get; set; }
    public bool RptEnabled { get; set; } = false;
    public bool OptFlds { get; set; } = false;
    public bool BufEna { get; set; } = false;
    public int TrgOps { get; set; } = 0;
    public int IntegPeriod { get; set; } = 0;
    public int RptID { get; set; } = 0;
    public bool? TrgTime { get; set; }
    public int? SinOpt { get; set; }
    public int? BufOpt { get; set; }
    public int? BufTm { get; set; }
    public int? SegID { get; set; }
    public int? SegNum { get; set; }
    public bool? RcvTimes { get; set; }
    public bool? EntryID { get; set; }
    public DateTime? TimeEntry { get; set; }
    public int? NumOfRecs { get; set; }
    public bool? DataSet { get; set; }
    public int? ReasonCode { get; set; }
    public bool? RcvApInvld { get; set; }
    public bool? RptRef { get; set; }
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
    public bool? RptIDRef { get; set; }
    public bool? RptDat { get; set; }
    public bool? RptQly { get; set; }
}

public class BufferedReportControlBlock : ReportControlBlock
{
    public bool BufOpt { get; set; } = false;
    public int BufTm { get; set; } = 0;
}

public class UnbufferedReportControlBlock : ReportControlBlock
{
}
