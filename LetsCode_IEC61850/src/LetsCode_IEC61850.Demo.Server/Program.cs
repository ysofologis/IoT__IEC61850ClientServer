using LetsCode_IEC61850.Core;
using LetsCode_IEC61850.Server;

namespace LetsCode_IEC61850.Demo.Server;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("IEC 61850 Demo Server");
        Console.WriteLine("====================");
        Console.WriteLine();
        
        var server = new Iec61850ServerBuilder()
            .WithServerName("DemoIED")
            .WithPort(102)
            .AddLogicalDevice(CreateTestLogicalDevice())
            .Build();
        
        Console.WriteLine($"Starting server on port {server.Port}...");
        
        await server.StartAsync();
        
        Console.WriteLine($"Server is running: {server.IsRunning}");
        Console.WriteLine();
        Console.WriteLine("Press any key to stop the server...");
        Console.ReadKey();
        
        await server.StopAsync();
        
        Console.WriteLine("Server stopped.");
    }
    
    static LogicalDevice CreateTestLogicalDevice()
    {
        var ld = new LogicalDevice("LD1");
        
        // Add LLN0
        var lln0 = LogicalNodeFactory.CreateLLN0();
        ld.AddNode(lln0);
        
        // Add LPHD0
        var lphd0 = LogicalNodeFactory.CreateLPHD0();
        ld.AddNode(lphd0);
        
        // Add MMXU (Measured Values)
        var mmxu = new LogicalNode
        {
            Name = "MMXU0",
            Prefix = "",
            Type = "MMXU"
        };
        
        // Add In phase measurements
        var mmxuIn = new DataObject { Name = "In" };
        mmxuIn.DataAttributes.Add(new DataAttribute { Name = "mag", FC = FunctionalConstraint.MX, Type = typeof(double), Value = 1.0 });
        mmxuIn.DataAttributes.Add(new DataAttribute { Name = "ang", FC = FunctionalConstraint.MX, Type = typeof(double), Value = 0.0 });
        mmxu.DataObjects.Add(mmxuIn);
        
        // Add PhV phase voltage measurements
        var mmxuPhV = new DataObject { Name = "PhV" };
        var phaseA = new DataObject { Name = "a" };
        phaseA.DataAttributes.Add(new DataAttribute { Name = "mag", FC = FunctionalConstraint.MX, Type = typeof(double), Value = 230.0 });
        mmxuPhV.SubDataObjects.Add(phaseA);
        var phaseB = new DataObject { Name = "b" };
        phaseB.DataAttributes.Add(new DataAttribute { Name = "mag", FC = FunctionalConstraint.MX, Type = typeof(double), Value = 230.0 });
        mmxuPhV.SubDataObjects.Add(phaseB);
        var phaseC = new DataObject { Name = "c" };
        phaseC.DataAttributes.Add(new DataAttribute { Name = "mag", FC = FunctionalConstraint.MX, Type = typeof(double), Value = 230.0 });
        mmxuPhV.SubDataObjects.Add(phaseC);
        mmxu.DataObjects.Add(mmxuPhV);
        
        ld.AddNode(mmxu);
        
        // Add XCBR (Circuit Breaker)
        var xcbr = new LogicalNode
        {
            Name = "XCBR0",
            Prefix = "",
            Type = "XCBR"
        };
        
        var xcbrPos = new DataObject { Name = "Pos" };
        xcbrPos.DataAttributes.Add(new DataAttribute { Name = "stVal", FC = FunctionalConstraint.SP, Type = typeof(bool), Value = false });
        xcbr.DataObjects.Add(xcbrPos);
        
        ld.AddNode(xcbr);
        
        return ld;
    }
}
