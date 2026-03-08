using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;

namespace LetsCode_IEC61850.Server;

public class InMemoryDatasetManager : IDatasetManager
{
    private readonly Dictionary<string, DataSet> _dataSets = new();
    private readonly object _lock = new();
    
    public Task<DataSet?> CreateDataSetAsync(string domainName, string name, IList<string> members)
    {
        lock (_lock)
        {
            var key = $"{domainName}.{name}";
            
            if (_dataSets.ContainsKey(key))
            {
                return Task.FromResult<DataSet?>(null);
            }
            
            var dataSet = new DataSet(domainName, name);
            
            foreach (var member in members)
            {
                dataSet.AddMember(member);
            }
            
            dataSet.ConfRev = 1;
            
            _dataSets[key] = dataSet;
            
            return Task.FromResult<DataSet?>(dataSet);
        }
    }
    
    public Task<bool> DeleteDataSetAsync(string domainName, string name)
    {
        lock (_lock)
        {
            var key = $"{domainName}.{name}";
            
            if (!_dataSets.ContainsKey(key))
            {
                return Task.FromResult(false);
            }
            
            var dataSet = _dataSets[key];
            
            if (dataSet.IsReferenced)
            {
                return Task.FromResult(false);
            }
            
            _dataSets.Remove(key);
            
            return Task.FromResult(true);
        }
    }
    
    public Task<DataSet?> GetDataSetAsync(string domainName, string name)
    {
        lock (_lock)
        {
            var key = $"{domainName}.{name}";
            
            if (_dataSets.TryGetValue(key, out var dataSet))
            {
                return Task.FromResult<DataSet?>(dataSet);
            }
            
            return Task.FromResult<DataSet?>(null);
        }
    }
    
    public Task<IList<DataSet>?> GetDataSetDirectoryAsync(string domainName)
    {
        lock (_lock)
        {
            var result = new List<DataSet>();
            
            foreach (var kvp in _dataSets)
            {
                if (kvp.Value.DomainName == domainName)
                {
                    result.Add(kvp.Value);
                }
            }
            
            return Task.FromResult<IList<DataSet>?>(result);
        }
    }
    
    public Task<IList<object>?> GetDataSetValuesAsync(string domainName, string name, IList<string> fcda)
    {
        lock (_lock)
        {
            var key = $"{domainName}.{name}";
            
            if (!_dataSets.TryGetValue(key, out var dataSet))
            {
                return Task.FromResult<IList<object>?>(null);
            }
            
            var values = new List<object>();
            
            foreach (var member in fcda)
            {
                values.Add(new object());
            }
            
            return Task.FromResult<IList<object>?>(values);
        }
    }
    
    public Task<bool> SetDataSetValuesAsync(string domainName, string name, IList<Tuple<string, object>> values)
    {
        lock (_lock)
        {
            var key = $"{domainName}.{name}";
            
            if (!_dataSets.TryGetValue(key, out var dataSet))
            {
                return Task.FromResult(false);
            }
            
            foreach (var value in values)
            {
                // In a real implementation, this would update the actual data
                _ = value;
            }
            
            return Task.FromResult(true);
        }
    }
}
