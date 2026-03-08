using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public enum ControlModel
{
    DirectWithNormalSecurity,
    SboWithNormalSecurity,
    DirectWithEnhancedSecurity,
    SboWithEnhancedSecurity
}

public enum OperStatus
{
    Normal,
    Selecting,
    Operating,
    Canceling
}

public class CtlObj
{
    public object? StVal { get; set; }
    public object? Pos { get; set; }
    public object? CmdInterLock { get; set; }
    public ControlModel? CtlModel { get; set; }
    public DateTime? OperTm { get; set; }
    public bool? Test { get; set; }
    public bool? Check { get; set; }
    public DateTime? OpRcvTm { get; set; }
    public DateTime? OpOkTm { get; set; }
    public DateTime? TmOpSndTm { get; set; }
    public DateTime? TmOpRcvTm { get; set; }
    public DateTime? TmCancelSndTm { get; set; }
    public DateTime? TmCancelRcvTm { get; set; }
    public DateTime? TmOperSndTm { get; set; }
    public DateTime? TmOperRcvTm { get; set; }
    public DateTime? TmPosSndTm { get; set; }
    public DateTime? TmPosRcvTm { get; set; }
    public DateTime? TmStsSndTm { get; set; }
    public DateTime? TmStsRcvTm { get; set; }
    public int? OriginCode { get; set; }
}
