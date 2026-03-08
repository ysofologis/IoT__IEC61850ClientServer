using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;

namespace LetsCode_IEC61850.Server;

public class ControlBlockManager : IDisposable
{
    private readonly GooseControlBlockManager _gooseManager;
    private readonly SampledValuesControlBlockManager _svManager;

    public ControlBlockManager(IDatasetManager datasetManager, IDataAccess dataAccess)
    {
        _gooseManager = new GooseControlBlockManager(datasetManager, dataAccess);
        _svManager = new SampledValuesControlBlockManager(datasetManager, dataAccess);
    }

    public GooseControlBlockManager GooseManager => _gooseManager;
    public SampledValuesControlBlockManager SVManager => _svManager;

    public async Task PublishAllAsync()
    {
        await _gooseManager.PublishAllAsync();
        await _svManager.PublishAllAsync();
    }

    public void Dispose()
    {
        _gooseManager.Dispose();
        _svManager.Dispose();
    }
}

public class GooseControlBlockManager : IDisposable
{
    private readonly Dictionary<string, GoooseControlBlock> _gooseControlBlocks = new();
    private readonly IDatasetManager _datasetManager;
    private readonly IDataAccess _dataAccess;
    private readonly object _lock = new();

    public GooseControlBlockManager(IDatasetManager datasetManager, IDataAccess dataAccess)
    {
        _datasetManager = datasetManager;
        _dataAccess = dataAccess;
    }

    public GoooseControlBlock? GetGooseControlBlock(string name)
    {
        lock (_lock)
        {
            return _gooseControlBlocks.TryGetValue(name, out var gcj) ? gcj : null;
        }
    }

    public void AddGooseControlBlock(GoooseControlBlock gooseCbj)
    {
        lock (_lock)
        {
            _gooseControlBlocks[gooseCbj.Name] = gooseCbj;
        }
    }

    public async Task PublishGooseMessageAsync(string gooseCbjName)
    {
        GoooseControlBlock? gooseCbj;
        lock (_lock)
        {
            if (!_gooseControlBlocks.TryGetValue(gooseCbjName, out gooseCbj))
                return;
        }

        if (gooseCbj == null || !gooseCbj.GoEna)
            return;

        var dataset = await _datasetManager.GetDataSetAsync(gooseCbj.DatSet, gooseCbj.DatSet);
        if (dataset == null || dataset.Members.Count == 0)
            return;

        var message = BuildGooseMessage(gooseCbj, dataset);
        if (message == null || message.Length == 0)
            return;

        try
        {
            using var udpClient = new UdpClient();
            udpClient.EnableBroadcast = true;
            udpClient.Send(message, message.Length, new IPEndPoint(IPAddress.Broadcast, 0));
        }
        catch
        {
        }
    }

    private byte[]? BuildGooseMessage(GoooseControlBlock gooseCbj, DataSet dataset)
    {
        var buffer = new List<byte>();

        buffer.Add(0x60);
        buffer.Add(0x01);
        buffer.Add(0x00);
        buffer.Add(0x01);

        var goIDBytes = gooseCbj.GoID != null ? System.Text.Encoding.ASCII.GetBytes(gooseCbj.GoID) : [];
        buffer.Add(0x80);
        buffer.Add((byte)goIDBytes.Length);
        buffer.AddRange(goIDBytes);

        var timeBuffer = GetTimeBuffer();
        buffer.AddRange(timeBuffer);

        var dataBuffer = GetDataBuffer(dataset);
        buffer.AddRange(dataBuffer);

        buffer[1] = (byte)(buffer.Count - 2);

        return buffer.ToArray();
    }

    private byte[] GetTimeBuffer()
    {
        var buffer = new List<byte>();
        var timestamp = DateTime.UtcNow;

        buffer.Add(0x81);
        buffer.Add(0x06);
        buffer.Add((byte)((timestamp.Year - 2000) >> 4));
        buffer.Add((byte)((timestamp.Year - 2000) & 0x0F));
        buffer.Add((byte)timestamp.Month);
        buffer.Add((byte)timestamp.Day);
        buffer.Add((byte)timestamp.Hour);
        buffer.Add((byte)timestamp.Minute);
        buffer.Add((byte)timestamp.Second);

        return buffer.ToArray();
    }

    private byte[] GetDataBuffer(DataSet dataset)
    {
        var buffer = new List<byte>();

        buffer.Add(0x82);
        buffer.Add(0x00);

        var data = new List<byte>();
        foreach (var member in dataset.Members)
        {
            var value = _dataAccess.ReadAsync(member, FunctionalConstraint.MX).Result;
            if (value != null)
            {
                var valueBytes = GetValueBytes(value);
                data.AddRange(valueBytes);
            }
        }

        buffer[1] = (byte)data.Count;
        buffer.AddRange(data);

        return buffer.ToArray();
    }

    private byte[] GetValueBytes(object value)
    {
        if (value is bool boolValue)
        {
            return [boolValue ? (byte)1 : (byte)0];
        }
        else if (value is int intValue)
        {
            return BitConverter.GetBytes(intValue);
        }
        else if (value is double doubleValue)
        {
            return BitConverter.GetBytes(doubleValue);
        }
        else if (value is string stringValue)
        {
            return System.Text.Encoding.ASCII.GetBytes(stringValue);
        }

        return [];
    }

    public async Task PublishAllAsync()
    {
        foreach (var gooseCbj in _gooseControlBlocks)
        {
            if (gooseCbj.Value.GoEna)
            {
                await PublishGooseMessageAsync(gooseCbj.Key);
            }
        }
    }

    public void Dispose()
    {
    }
}

public class SampledValuesControlBlockManager : IDisposable
{
    private readonly Dictionary<string, SampledValuesControlBlock> _svControlBlocks = new();
    private readonly IDatasetManager _datasetManager;
    private readonly IDataAccess _dataAccess;
    private readonly object _lock = new();

    public SampledValuesControlBlockManager(IDatasetManager datasetManager, IDataAccess dataAccess)
    {
        _datasetManager = datasetManager;
        _dataAccess = dataAccess;
    }

    public SampledValuesControlBlock? GetControlBlock(string name)
    {
        lock (_lock)
        {
            return _svControlBlocks.TryGetValue(name, out var svbj) ? svbj : null;
        }
    }

    public void AddControlBlock(SampledValuesControlBlock svCbj)
    {
        lock (_lock)
        {
            _svControlBlocks[svCbj.Name] = svCbj;
        }
    }

    public async Task PublishMessageAsync(string svCbjName)
    {
        SampledValuesControlBlock? svCbj;
        lock (_lock)
        {
            if (!_svControlBlocks.TryGetValue(svCbjName, out svCbj))
                return;
        }

        if (svCbj == null || !svCbj.GoEna)
            return;

        var dataset = await _datasetManager.GetDataSetAsync(svCbj.DatSet, svCbj.DatSet);
        if (dataset == null || dataset.Members.Count == 0)
            return;

        var message = BuildSampledValuesMessage(svCbj, dataset);
        if (message == null || message.Length == 0)
            return;

        try
        {
            using var udpClient = new UdpClient();
            udpClient.EnableBroadcast = true;
            udpClient.Send(message, message.Length, new IPEndPoint(IPAddress.Broadcast, 0));
        }
        catch
        {
        }
    }

    private byte[]? BuildSampledValuesMessage(SampledValuesControlBlock svCbj, DataSet dataset)
    {
        var buffer = new List<byte>();

        buffer.Add(0xA0);
        buffer.Add(0x00);

        var timeBuffer = GetTimeBuffer();
        buffer.AddRange(timeBuffer);

        var dataBuffer = GetDataBuffer(dataset);
        buffer.AddRange(dataBuffer);

        buffer[1] = (byte)(buffer.Count - 2);

        return buffer.ToArray();
    }

    private byte[] GetTimeBuffer()
    {
        var buffer = new List<byte>();
        var timestamp = DateTime.UtcNow;

        buffer.Add(0x81);
        buffer.Add(0x06);
        buffer.Add((byte)((timestamp.Year - 2000) >> 4));
        buffer.Add((byte)((timestamp.Year - 2000) & 0x0F));
        buffer.Add((byte)timestamp.Month);
        buffer.Add((byte)timestamp.Day);
        buffer.Add((byte)timestamp.Hour);
        buffer.Add((byte)timestamp.Minute);
        buffer.Add((byte)timestamp.Second);

        return buffer.ToArray();
    }

    private byte[] GetDataBuffer(DataSet dataset)
    {
        var buffer = new List<byte>();

        buffer.Add(0x82);
        buffer.Add(0x00);

        var data = new List<byte>();
        foreach (var member in dataset.Members)
        {
            var value = _dataAccess.ReadAsync(member, FunctionalConstraint.MX).Result;
            if (value != null)
            {
                var valueBytes = GetValueBytes(value);
                data.AddRange(valueBytes);
            }
        }

        buffer[1] = (byte)data.Count;
        buffer.AddRange(data);

        return buffer.ToArray();
    }

    private byte[] GetValueBytes(object value)
    {
        if (value is bool boolValue)
        {
            return [boolValue ? (byte)1 : (byte)0];
        }
        else if (value is int intValue)
        {
            return BitConverter.GetBytes(intValue);
        }
        else if (value is double doubleValue)
        {
            return BitConverter.GetBytes(doubleValue);
        }
        else if (value is string stringValue)
        {
            return System.Text.Encoding.ASCII.GetBytes(stringValue);
        }

        return [];
    }

    public async Task PublishAllAsync()
    {
        foreach (var svCbj in _svControlBlocks)
        {
            if (svCbj.Value.GoEna)
            {
                await PublishMessageAsync(svCbj.Key);
            }
        }
    }

    public void Dispose()
    {
    }
}
