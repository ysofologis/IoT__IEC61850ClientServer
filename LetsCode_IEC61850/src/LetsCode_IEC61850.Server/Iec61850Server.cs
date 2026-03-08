using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;
using LetsCode_IEC61850.Mms;

namespace LetsCode_IEC61850.Server;

public class Iec61850Server : IIEC61850Server, IDisposable
{
    private MmsServer? _mmsServer;
    private readonly Dictionary<string, LogicalDevice> _logicalDevices = new();
    private readonly IDataAccess _dataAccess;
    
    public string ServerName { get; private set; } = string.Empty;
    public int Port { get; private set; } = 102;
    public bool IsRunning { get; private set; }
    
    public Iec61850Server(IDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }
    
    public Iec61850Server WithServerName(string name)
    {
        ServerName = name;
        return this;
    }
    
    public Iec61850Server WithPort(int port)
    {
        Port = port;
        return this;
    }
    
    public Iec61850Server AddLogicalDevice(LogicalDevice device)
    {
        _logicalDevices[device.Name] = device;
        return this;
    }
    
    public async Task StartAsync()
    {
        if (_mmsServer != null)
        {
            return;
        }
        
        _mmsServer = new MmsServer(Port);
        
        var initialized = await _mmsServer.InitializeAsync();
        
        if (initialized)
        {
            IsRunning = true;
        }
    }
    
    public async Task StopAsync()
    {
        if (_mmsServer != null)
        {
            await _mmsServer.ShutdownAsync();
            IsRunning = false;
        }
    }
    
    public Task<bool> IsConnectedAsync(string clientId)
    {
        return Task.FromResult(false);
    }
    
    public void Dispose()
    {
        StopAsync().Wait();
    }
}

public class Iec61850ServerBuilder
{
    private string _serverName = "IED";
    private int _port = 102;
    private readonly List<LogicalDevice> _logicalDevices = new();
    private IDataAccess? _dataAccess;
    
    public Iec61850ServerBuilder WithServerName(string name)
    {
        _serverName = name;
        return this;
    }
    
    public Iec61850ServerBuilder WithPort(int port)
    {
        _port = port;
        return this;
    }
    
    public Iec61850ServerBuilder AddLogicalDevice(LogicalDevice device)
    {
        _logicalDevices.Add(device);
        return this;
    }
    
    public Iec61850ServerBuilder WithDataAccess(IDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
        return this;
    }
    
    public Iec61850Server Build()
    {
        var dataAccess = _dataAccess ?? new InMemoryDataAccess();
        
        var server = new Iec61850Server(dataAccess)
            .WithServerName(_serverName)
            .WithPort(_port);
        
        foreach (var device in _logicalDevices)
        {
            server.AddLogicalDevice(device);
        }
        
        return server;
    }
}
