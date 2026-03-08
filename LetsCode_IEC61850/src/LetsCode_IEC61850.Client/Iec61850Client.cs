using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;

namespace LetsCode_IEC61850.Client;

public class Iec61850Client : IDisposable
{
    private TcpClient? _client;
    private NetworkStream? _stream;
    private readonly object _lock = new();
    private bool _connected = false;
    
    public string? ServerAddress { get; private set; }
    public int Port { get; private set; } = 102;
    public bool IsConnected => _connected;
    
    public event EventHandler<ConnectedEventArgs>? Connected;
    public event EventHandler<DisconnectedEventArgs>? Disconnected;
    
    public async Task<bool> ConnectAsync(string serverAddress, int port = 102)
    {
        try
        {
            _client = new TcpClient();
            await _client.ConnectAsync(serverAddress, port);
            
            _stream = _client.GetStream();
            ServerAddress = serverAddress;
            Port = port;
            _connected = true;
            
            Connected?.Invoke(this, new ConnectedEventArgs(serverAddress, port));
            
            // Start background reader
            _ = ReadLoopAsync();
            
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    private async Task ReadLoopAsync()
    {
        if (_stream == null) return;
        
        var buffer = new byte[4096];
        
        while (_connected && _client != null && _client.Connected)
        {
            try
            {
                if (_stream.DataAvailable)
                {
                    var bytesRead = await _stream.ReadAsync(buffer.AsMemory(0, buffer.Length));
                    
                    if (bytesRead > 0)
                    {
                        var responseBytes = new byte[bytesRead];
                        Buffer.BlockCopy(buffer, 0, responseBytes, 0, bytesRead);
                        
                        OnResponseReceived(responseBytes);
                    }
                }
                
                await Task.Delay(10);
            }
            catch
            {
                break;
            }
        }
        
        await DisconnectAsync();
    }
    
    protected virtual void OnResponseReceived(byte[] response)
    {
        ResponseReceived?.Invoke(this, new ResponseReceivedEventArgs(response));
    }
    
    public event EventHandler<ResponseReceivedEventArgs>? ResponseReceived;
    
    public async Task<bool> DisconnectAsync()
    {
        _connected = false;
        
        if (_stream != null)
        {
            await _stream.DisposeAsync();
            _stream = null;
        }
        
        if (_client != null)
        {
            _client.Close();
            _client.Dispose();
            _client = null;
        }
        
        Disconnected?.Invoke(this, new DisconnectedEventArgs());
        
        return true;
    }
    
    public async Task<bool> ReadAsync(string path, FunctionalConstraint fc, object? value)
    {
        if (!_connected || _stream == null) return false;
        
        // Create MMS Read request
        var request = CreateReadRequest(path, fc);
        
        await _stream.WriteAsync(request);
        await _stream.FlushAsync();
        
        return true;
    }
    
    public async Task<bool> WriteAsync(string path, FunctionalConstraint fc, object value)
    {
        if (!_connected || _stream == null) return false;
        
        // Create MMS Write request
        var request = CreateWriteRequest(path, fc, value);
        
        await _stream.WriteAsync(request);
        await _stream.FlushAsync();
        
        return true;
    }
    
    public async Task<bool> WriteRawAsync(byte[] data)
    {
        if (!_connected || _stream == null) return false;
        
        await _stream.WriteAsync(data);
        await _stream.FlushAsync();
        
        return true;
    }
    
    private byte[] CreateReadRequest(string path, FunctionalConstraint fc)
    {
        // Simplified MMS Read request
        var parts = path.Split('/');
        if (parts.Length < 2) return [];
        
        var ldName = parts[0];
        var lnName = parts[1];
        
        // Create MMSGetNameList request (simplified)
        var request = new byte[16];
        request[0] = 0x60; // MMS Initiate request
        request[1] = 0x0E; // Length
        
        return request;
    }
    
    private byte[] CreateWriteRequest(string path, FunctionalConstraint fc, object value)
    {
        // Simplified MMS Write request
        var request = new byte[16];
        request[0] = 0x62; // MMS Write request
        
        return request;
    }
    
    public void Dispose()
    {
        DisconnectAsync().Wait();
    }
}

public class ConnectedEventArgs : EventArgs
{
    public string ServerAddress { get; }
    public int Port { get; }
    
    public ConnectedEventArgs(string serverAddress, int port)
    {
        ServerAddress = serverAddress;
        Port = port;
    }
}

public class DisconnectedEventArgs : EventArgs
{
}

public class ResponseReceivedEventArgs : EventArgs
{
    public byte[] Response { get; }
    
    public ResponseReceivedEventArgs(byte[] response)
    {
        Response = response;
    }
}
