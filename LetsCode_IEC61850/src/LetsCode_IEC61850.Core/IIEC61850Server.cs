using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LetsCode_IEC61850.Core;

public interface IIEC61850Server
{
    string ServerName { get; }
    int Port { get; }
    bool IsRunning { get; }
    
    Task StartAsync();
    Task StopAsync();
    Task<bool> IsConnectedAsync(string clientId);
}
