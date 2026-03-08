using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public class LogicalNodeFactory
{
    public static LogicalNode CreateLLN0(string prefix = "")
    {
        var ln = new LogicalNode
        {
            Name = "LLN0",
            Prefix = prefix,
            Type = "LLN0"
        };
        
        // Standard LLN0 attributes
        ln.DataObjects.Add(CreateDataObject("Mod", typeof(bool)));
        ln.DataObjects.Add(CreateDataObject("Health", typeof(string)));
        ln.DataObjects.Add(CreateDataObject("Nsoi", typeof(int)));
        ln.DataObjects.Add(CreateDataObject("Csi", typeof(int)));
        
        return ln;
    }
    
    public static LogicalNode CreateLPHD0(string prefix = "")
    {
        var ln = new LogicalNode
        {
            Name = "LPHD0",
            Prefix = prefix,
            Type = "LPHD0"
        };
        
        // Standard LPHD0 attributes
        ln.DataObjects.Add(CreateDataObject("PhyNam", typeof(string)));
        ln.DataObjects.Add(CreateDataObject("PhyHealth", typeof(string)));
        ln.DataObjects.Add(CreateDataObject("Sim", typeof(bool)));
        
        return ln;
    }
    
    private static DataObject CreateDataObject(string name, Type type)
    {
        var obj = new DataObject
        {
            Name = name
        };
        
        obj.DataAttributes.Add(new DataAttribute
        {
            Name = "stVal",
            FC = FunctionalConstraint.ST,
            Type = type
        });
        
        return obj;
    }
}
