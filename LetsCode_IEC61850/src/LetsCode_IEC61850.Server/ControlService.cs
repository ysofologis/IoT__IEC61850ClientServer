using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;

namespace LetsCode_IEC61850.Server;

public class ControlService
{
    private readonly InMemoryDataAccess _dataAccess;
    
    public ControlService(InMemoryDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }
    
    public async Task<bool> SelectAsync(string path, object value)
    {
        var ctlObj = await _dataAccess.ReadAsync(path, FunctionalConstraint.CO);
        
        if (ctlObj == null)
        {
            return false;
        }
        
        // Update ctlObj with selecting status
        await _dataAccess.WriteAsync(path, FunctionalConstraint.CO, value);
        
        return true;
    }
    
    public async Task<bool> OperateAsync(string path, object value)
    {
        var ctlObj = await _dataAccess.ReadAsync(path, FunctionalConstraint.CO);
        
        if (ctlObj == null)
        {
            return false;
        }
        
        // Update ctlObj with operating status
        await _dataAccess.WriteAsync(path, FunctionalConstraint.CO, value);
        
        return true;
    }
    
    public async Task<bool> CancelAsync(string path)
    {
        var ctlObj = await _dataAccess.ReadAsync(path, FunctionalConstraint.CO);
        
        if (ctlObj == null)
        {
            return false;
        }
        
        // Update ctlObj with canceling status
        await _dataAccess.WriteAsync(path, FunctionalConstraint.CO, default);
        
        return true;
    }
    
    public async Task<bool> CheckConstraintAsync(string path, string checkType)
    {
        var checkValue = await _dataAccess.ReadAsync(path, FunctionalConstraint.CO);
        
        if (checkValue == null)
        {
            return false;
        }
        
        // For now, always return true (in a real implementation, this would
        // perform synchrocheck, interlocking checks, etc.)
        _ = checkType;
        
        return true;
    }
    
    public async Task<bool> SetTimeAsync(string path, DateTime time)
    {
        if (time <= DateTime.Now)
        {
            return false;
        }
        
        await _dataAccess.WriteAsync(path, FunctionalConstraint.CO, time);
        
        return true;
    }
}
