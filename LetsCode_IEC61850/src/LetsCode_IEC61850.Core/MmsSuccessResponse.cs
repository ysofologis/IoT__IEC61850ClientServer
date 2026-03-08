using System;
using System.Threading.Tasks;

namespace LetsCode_IEC61850.Core;

public class MmsSuccessResponse<T>
{
    public T? Data { get; set; }
    public int? DataTypeId { get; set; }
}
