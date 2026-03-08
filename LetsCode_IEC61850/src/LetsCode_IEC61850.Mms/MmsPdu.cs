using System;
using System.Collections.Generic;
using System.Text;

namespace LetsCode_IEC61850.Mms;

public class MmsPdu
{
    public MmsServiceType ServiceType { get; set; }
    public byte[] RequestId { get; set; } = [];
    public byte[] Data { get; set; } = [];
}

public static class MmsEncoder
{
    public static byte[] EncodeReadRequest(string variableName, string? className = null)
    {
        var buffer = new List<byte>();
        
        buffer.Add(0xA0); 
        buffer.Add(0);
        
        var nameBytes = Encoding.ASCII.GetBytes(variableName);
        buffer.Add(0x80);
        buffer.Add((byte)nameBytes.Length);
        buffer.AddRange(nameBytes);
        
        buffer[1] = (byte)(buffer.Count - 2);
        
        return buffer.ToArray();
    }
    
    public static byte[] EncodeWriteRequest(string variableName, byte[] value, string? className = null)
    {
        var buffer = new List<byte>();
        
        buffer.Add(0xA2);
        buffer.Add(0);
        
        var nameBytes = Encoding.ASCII.GetBytes(variableName);
        buffer.Add(0x80);
        buffer.Add((byte)nameBytes.Length);
        buffer.AddRange(nameBytes);
        
        buffer.Add(0xA1);
        buffer.Add((byte)value.Length);
        buffer.AddRange(value);
        
        buffer[1] = (byte)(buffer.Count - 2);
        
        return buffer.ToArray();
    }
    
    public static byte[] EncodeInitiateRequest()
    {
        var buffer = new byte[16];
        buffer[0] = 0x60;
        buffer[1] = 0x0E;
        buffer[2] = 0x02;
        buffer[3] = 0x01;
        buffer[4] = 0x00;
        buffer[5] = 0x02;
        buffer[6] = 0x01;
        buffer[7] = 0x01;
        buffer[8] = 0x02;
        buffer[9] = 0x01;
        buffer[10] = 0x02;
        buffer[11] = 0x81;
        buffer[12] = 0x80;
        buffer[13] = 0x00;
        buffer[14] = 0x00;
        buffer[15] = 0x00;
        
        return buffer;
    }
}
