using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace LetsCode_IEC61850.Mms;

public class MmsServer : IDisposable
{
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly List<TcpClient> _clients = new();
    private readonly object _clientsLock = new();
    
    public int Port { get; set; } = 102;
    public bool IsRunning { get; private set; }
    
    public MmsServer(int port = 102)
    {
        Port = port;
    }
    
    public async Task<bool> InitializeAsync()
    {
        try
        {
            _listener = new TcpListener(IPAddress.Any, Port);
            _listener.Start();
            _cts = new CancellationTokenSource();
            IsRunning = true;
            
            _ = AcceptClientsAsync();
            
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    private async Task AcceptClientsAsync()
    {
        while (_listener != null)
        {
            try
            {
                var client = await _listener.AcceptTcpClientAsync();
                lock (_clientsLock)
                {
                    _clients.Add(client);
                }
                _ = HandleClientAsync(client);
            }
            catch
            {
                break;
            }
        }
    }
    
    private async Task HandleClientAsync(TcpClient client)
    {
        try
        {
            using var stream = client.GetStream();
            
            while (client.Connected)
            {
                if (stream.CanRead && stream.DataAvailable)
                {
                    var buffer = new byte[client.ReceiveBufferSize];
                    var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    
                    if (bytesRead > 0)
                    {
                        var requestBytes = new byte[bytesRead];
                        Array.Copy(buffer, requestBytes, bytesRead);
                        
                        var response = ProcessRequest(requestBytes);
                        
                        if (response.Length > 0)
                        {
                            await stream.WriteAsync(response, 0, response.Length);
                        }
                    }
                }
                
                await Task.Delay(10);
            }
        }
        finally
        {
            lock (_clientsLock)
            {
                _clients.Remove(client);
            }
            client.Dispose();
        }
    }
    
    private byte[] ProcessRequest(ReadOnlySpan<byte> request)
    {
        if (request.Length < 4)
        {
            return [];
        }
        
        var serviceType = (MmsServiceType)request[0];
        
        return serviceType switch
        {
            MmsServiceType.Initiate => HandleInitiate(request),
            MmsServiceType.Release => HandleRelease(request),
            MmsServiceType.Abort => HandleAbort(request),
            MmsServiceType.Read => HandleRead(request),
            MmsServiceType.Write => HandleWrite(request),
            MmsServiceType.DefineNamedVariableList => HandleDefineNamedVariableList(request),
            MmsServiceType.DeleteNamedVariableList => HandleDeleteNamedVariableList(request),
            MmsServiceType.GetNameList => HandleGetNameList(request),
            _ => []
        };
    }
    
    private byte[] HandleInitiate(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] HandleRelease(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] HandleAbort(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] HandleRead(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] HandleWrite(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] HandleDefineNamedVariableList(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] HandleDeleteNamedVariableList(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] HandleGetNameList(ReadOnlySpan<byte> request)
    {
        return NewResponse(MmsErrorType.None);
    }
    
    private byte[] NewResponse(MmsErrorType error)
    {
        var response = new byte[4];
        response[0] = 0x60;
        response[1] = 0x02;
        response[2] = 0x01;
        response[3] = (byte)error;
        return response;
    }
    
    public async Task ShutdownAsync()
    {
        IsRunning = false;
        
        _cts?.Cancel();
        
        lock (_clientsLock)
        {
            foreach (var client in _clients)
            {
                try
                {
                    client.Dispose();
                }
                catch
                {
                }
            }
            _clients.Clear();
        }
        
        _listener?.Stop();
    }
    
    public void Dispose()
    {
        ShutdownAsync().Wait();
    }
}
