using System;
using System.Threading.Tasks;

namespace LetsCode_IEC61850.Core;

public class MmsErrorResponse
{
    public int ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}
