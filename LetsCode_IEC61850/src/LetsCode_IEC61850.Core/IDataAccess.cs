using System.Collections.Generic;
using System.Threading.Tasks;

namespace LetsCode_IEC61850.Core;

public interface IDataAccess
{
    Task<object?> ReadAsync(string path, FunctionalConstraint fc);
    Task<bool> WriteAsync(string path, FunctionalConstraint fc, object value);
    Task<IList<string>> GetDirectoryAsync(string path);
}
