using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class DataSet
{
    public string Name { get; set; } = string.Empty;
    public string DomainName { get; set; } = string.Empty;
    public List<string> Members { get; } = new();
    public int ConfRev { get; set; }
    public int? MaxEntries { get; set; }
    public bool IsReferenced { get; set; } = false;
    
    public DataSet(string domainName, string name)
    {
        DomainName = domainName;
        Name = name;
    }
    
    public void AddMember(string member)
    {
        if (!Members.Contains(member))
        {
            Members.Add(member);
        }
    }
    
    public void RemoveMember(string member)
    {
        if (Members.Contains(member))
        {
            Members.Remove(member);
            ConfRev++;
        }
    }
}

public interface IDatasetManager
{
    Task<DataSet?> CreateDataSetAsync(string domainName, string name, IList<string> members);
    Task<bool> DeleteDataSetAsync(string domainName, string name);
    Task<DataSet?> GetDataSetAsync(string domainName, string name);
    Task<IList<DataSet>?> GetDataSetDirectoryAsync(string domainName);
    Task<IList<object>?> GetDataSetValuesAsync(string domainName, string name, IList<string> fcda);
    Task<bool> SetDataSetValuesAsync(string domainName, string name, IList<Tuple<string, object>> values);
}
