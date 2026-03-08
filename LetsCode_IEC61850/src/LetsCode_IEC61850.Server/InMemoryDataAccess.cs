using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;

namespace LetsCode_IEC61850.Server;

public class InMemoryDataAccess : IDataAccess
{
    private readonly Dictionary<string, Dictionary<FunctionalConstraint, object>> _dataStore = new();
    
    public Task<object?> ReadAsync(string path, FunctionalConstraint fc)
    {
        if (_dataStore.TryGetValue(path, out var fcValues) && fcValues.TryGetValue(fc, out var value))
        {
            return Task.FromResult<object?>(value);
        }
        
        return Task.FromResult<object?>(null);
    }
    
    public Task<bool> WriteAsync(string path, FunctionalConstraint fc, object value)
    {
        if (!_dataStore.ContainsKey(path))
        {
            _dataStore[path] = new Dictionary<FunctionalConstraint, object>();
        }
        
        _dataStore[path][fc] = value;
        
        return Task.FromResult(true);
    }
    
    public Task<IList<string>> GetDirectoryAsync(string path)
    {
        return Task.FromResult<IList<string>>(new List<string>());
    }
}
