using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LetsCode_IEC61850.Client;
using LetsCode_IEC61850.Core;
using LetsCode_IEC61850.Mms;

namespace LetsCode_IEC61850.Demo.Client;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private Iec61850Client? _client;
    private bool _isConnected = false;
    
    private string _serverAddress = "127.0.0.1";
    private int _port = 102;
    private string _path = "LD1/LLN0/stVal";
    private string _value = "true";
    private bool _isSboMode = false;
    private string _logMessages = "";
    
    private Button? _connectButton;
    private Button? _disconnectButton;
    private Button? _readButton;
    private Button? _writeButton;
    private Button? _clearLogButton;
    
    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        
        _connectButton = this.FindControl<Button>("ConnectButton");
        _disconnectButton = this.FindControl<Button>("DisconnectButton");
        _readButton = this.FindControl<Button>("ReadButton");
        _writeButton = this.FindControl<Button>("WriteButton");
        _clearLogButton = this.FindControl<Button>("ClearLogButton");
        
        _connectButton.Click += OnConnectClick;
        _disconnectButton.Click += OnDisconnectClick;
        _readButton.Click += OnReadClick;
        _writeButton.Click += OnWriteClick;
        _clearLogButton.Click += OnClearLogClick;
    }
    
    public string ServerAddress
    {
        get => _serverAddress;
        set
        {
            _serverAddress = value;
            OnPropertyChanged();
        }
    }
    
    public int Port
    {
        get => _port;
        set
        {
            _port = value;
            OnPropertyChanged();
        }
    }
    
    public string Path
    {
        get => _path;
        set
        {
            _path = value;
            OnPropertyChanged();
        }
    }
    
    public string Value
    {
        get => _value;
        set
        {
            _value = value;
            OnPropertyChanged();
        }
    }
    
    public bool IsSboMode
    {
        get => _isSboMode;
        set
        {
            _isSboMode = value;
            OnPropertyChanged();
        }
    }
    
    public string LogMessages
    {
        get => _logMessages;
        set
        {
            _logMessages = value;
            OnPropertyChanged();
        }
    }
    
    private async Task SendInitiateRequest()
    {
        if (_client == null || !_client.IsConnected) return;
        
        var request = MmsEncoder.EncodeInitiateRequest();
        await _client.WriteRawAsync(request);
    }
    
    private async void OnConnectClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Log($"Connecting to {_serverAddress}:{_port}...");
        
        _client = new Iec61850Client();
        _client.Connected += OnClientConnected;
        _client.Disconnected += OnClientDisconnected;
        _client.ResponseReceived += OnClientResponseReceived;
        
        var result = await _client.ConnectAsync(ServerAddress, Port);
        
        if (result)
        {
            _isConnected = true;
            if (_connectButton != null) _connectButton.IsEnabled = false;
            if (_disconnectButton != null) _disconnectButton.IsEnabled = true;
            Log($"Connected successfully to {_serverAddress}:{_port}");
            Log("Sending MMS Initiate Request...");
            await SendInitiateRequest();
        }
        else
        {
            Log($"Failed to connect to {_serverAddress}:{_port}");
        }
    }
    
    private async void OnDisconnectClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_client != null)
        {
            Log("Disconnecting...");
            await _client.DisconnectAsync();
            _client = null;
            _isConnected = false;
            if (_connectButton != null) _connectButton.IsEnabled = true;
            if (_disconnectButton != null) _disconnectButton.IsEnabled = false;
            Log("Disconnected");
        }
    }
    
    private async void OnReadClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!_isConnected || _client == null)
        {
            Log("Not connected");
            return;
        }
        
        Log($"Reading from {Path}...");
        
        var parts = Path.Split('/');
        if (parts.Length < 2)
        {
            Log("Invalid path format. Use LD/LN/DO/DA");
            return;
        }
        
        var ldName = parts[0];
        var lnName = parts[1];
        var doName = parts.Length > 2 ? parts[2] : "";
        var daName = parts.Length > 3 ? parts[3] : "";
        
        var variableName = $"{ldName}/{lnName}/{doName}/{daName}";
        
        var request = MmsEncoder.EncodeReadRequest(variableName);
        await _client.WriteRawAsync(request);
        
        Log($"MMS Read request sent for {variableName}");
    }
    
    private async void OnWriteClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!_isConnected || _client == null)
        {
            Log("Not connected");
            return;
        }
        
        Log($"Writing {Value} to {Path}...");
        
        var parts = Path.Split('/');
        if (parts.Length < 2)
        {
            Log("Invalid path format. Use LD/LN/DO/DA");
            return;
        }
        
        var ldName = parts[0];
        var lnName = parts[1];
        var doName = parts.Length > 2 ? parts[2] : "";
        var daName = parts.Length > 3 ? parts[3] : "";
        
        var variableName = $"{ldName}/{lnName}/{doName}/{daName}";
        
        byte[] valueBytes;
        if (bool.TryParse(Value, out bool boolValue))
        {
            valueBytes = [0x01, boolValue ? (byte)0xFF : (byte)0x00];
        }
        else if (double.TryParse(Value, out double doubleValue))
        {
            valueBytes = BitConverter.GetBytes(doubleValue);
        }
        else
        {
            valueBytes = System.Text.Encoding.ASCII.GetBytes(Value);
        }
        
        var request = MmsEncoder.EncodeWriteRequest(variableName, valueBytes);
        await _client.WriteRawAsync(request);
        
        Log($"MMS Write request sent for {variableName}");
    }
    
    private void OnClearLogClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        LogMessages = "";
    }
    
    private void OnClientConnected(object? sender, ConnectedEventArgs e)
    {
        Log($"Client connected to {e.ServerAddress}:{e.Port}");
    }
    
    private void OnClientDisconnected(object? sender, DisconnectedEventArgs e)
    {
        Log("Client disconnected");
        if (_connectButton != null) _connectButton.IsEnabled = true;
        if (_disconnectButton != null) _disconnectButton.IsEnabled = false;
    }
    
    private void OnClientResponseReceived(object? sender, ResponseReceivedEventArgs e)
    {
        Log($"Response: {BitConverter.ToString(e.Response)}");
        
        if (e.Response.Length > 0)
        {
            var responseType = e.Response[0];
            switch (responseType)
            {
                case 0x61: // Initiate response
                    Log("MMS Initiate response received");
                    break;
                case 0x62: // Get NAME-LIST response
                    Log("MMS Get NAME-LIST response received");
                    ParseReadResponse(e.Response);
                    break;
                case 0x63: // Read response
                    Log("MMS Read response received");
                    ParseReadResponse(e.Response);
                    break;
                case 0x64: // Write response
                    Log("MMS Write response received");
                    break;
                case 0x67: // Reject/Abort
                    Log($"MMS Error response: {BitConverter.ToString(e.Response)}");
                    break;
            }
        }
    }
    
    private void ParseReadResponse(byte[] response)
    {
        if (response.Length > 10)
        {
            var dataStart = 6;
            if (dataStart < response.Length)
            {
                var dataLength = response[dataStart - 1];
                if (dataStart + dataLength <= response.Length)
                {
                    var valueBytes = new byte[dataLength];
                    Buffer.BlockCopy(response, dataStart, valueBytes, 0, dataLength);
                    
                    if (valueBytes.Length >= 2)
                    {
                        if (valueBytes[0] == 0x01)
                        {
                            var boolValue = valueBytes[1] != 0;
                            Log($"Read result: {boolValue}");
                        }
                        else if (valueBytes.Length == 8)
                        {
                            var doubleValue = BitConverter.ToDouble(valueBytes);
                            Log($"Read result: {doubleValue}");
                        }
                        else
                        {
                            var stringValue = System.Text.Encoding.ASCII.GetString(valueBytes);
                            Log($"Read result: {stringValue}");
                        }
                    }
                }
            }
        }
    }
    
    private void Log(string message)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        LogMessages += $"[{timestamp}] {message}\n";
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

class App : Application
{
}

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var app = AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .StartWithClassicDesktopLifetime(args);
    }
}
