using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;
using LetsCode_IEC61850.Mms;
using LetsCode_IEC61850.Server;

namespace LetsCode_IEC61850.Server;

public class SclConfiguration
{
    public string IedName { get; set; } = string.Empty;
    public string DataTypeTemplatePath { get; set; } = string.Empty;
    public List<LogicalDevice> LogicalDevices { get; } = new();
    public List<SettingGroupControlBlock> SettingGroupControlBlocks { get; } = new();
    public List<GoooseControlBlock> GooseControlBlocks { get; } = new();
    public List<BufferedReportControlBlock> BufferedReportControlBlocks { get; } = new();
    public List<UnbufferedReportControlBlock> UnbufferedReportControlBlocks { get; } = new();
    public List<SampledValuesControlBlock> SampledValuesControlBlocks { get; } = new();
    public SecurityConfiguration SecurityConfig { get; set; } = new();
    public ServiceCapabilities ServiceCapabilities { get; set; } = new();
}

public class ServiceCapabilities
{
    public int MaxLogControlBlocks { get; set; } = 10;
    public int MaxGooseControlBlocks { get; set; } = 10;
    public int MaxBufferedReports { get; set; } = 10;
    public int MaxUnbufferedReports { get; set; } = 10;
    public int MaxDatasets { get; set; } = 100;
    public int MaxEntriesPerDataset { get; set; } = 100;
    public int MaxClients { get; set; } = 100;
    public bool SupportsTls { get; set; } = true;
    public bool SupportsGoose { get; set; } = true;
    public bool SupportsSampledValues { get; set; } = true;
    public bool SupportsReporting { get; set; } = true;
}

public interface ISclParser
{
    Task<SclConfiguration> ParseAsync(string filePath);
    Task<bool> ValidateAsync(SclConfiguration config);
}

public class SimpleSclParser : ISclParser
{
    public async Task<SclConfiguration> ParseAsync(string filePath)
    {
        var config = new SclConfiguration();
        
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"SCL file not found: {filePath}", filePath);
        }
        
        var content = await File.ReadAllTextAsync(filePath);
        
        // Simple XML parsing for demonstration
        // In production, use proper XML parser
        
        config.IedName = ExtractValue(content, "<Header", "name=", "\"");
        config.DataTypeTemplatePath = ExtractValue(content, "<DataTypeTemplate>", "id=", "\"");
        
        // Extract logical devices
        var ldStart = content.IndexOf("<AccessPoint", StringComparison.OrdinalIgnoreCase);
        while (ldStart >= 0)
        {
            var ldEnd = content.IndexOf("</AccessPoint>", ldStart, StringComparison.OrdinalIgnoreCase);
            if (ldEnd < 0) break;
            
            var ldXml = content.Substring(ldStart, ldEnd - ldStart + 14);
            var ldName = ExtractValue(ldXml, "name=", "\"", "\"");
            
            if (!string.IsNullOrEmpty(ldName))
            {
                config.LogicalDevices.Add(new LogicalDevice(ldName));
            }
            
            ldStart = content.IndexOf("<AccessPoint", ldEnd, StringComparison.OrdinalIgnoreCase);
        }
        
        // Extract control blocks (simplified)
        var gcbStart = content.IndexOf("<GSEControl", StringComparison.OrdinalIgnoreCase);
        while (gcbStart >= 0)
        {
            var gcbEnd = content.IndexOf("</GSEControl>", gcbStart, StringComparison.OrdinalIgnoreCase);
            if (gcbEnd < 0) break;
            
            var gcbXml = content.Substring(gcbStart, gcbEnd - gcbStart + 13);
            var gcbName = ExtractValue(gcbXml, "name=", "\"", "\"");
            var gcbDatSet = ExtractValue(gcbXml, "datSet=", "\"", "\"");
            
            if (!string.IsNullOrEmpty(gcbName))
            {
                var gcb = new GoooseControlBlock(gcbName, gcbDatSet);
                config.GooseControlBlocks.Add(gcb);
            }
            
            gcbStart = content.IndexOf("<GSEControl", gcbEnd, StringComparison.OrdinalIgnoreCase);
        }
        
        // Extract security configuration
        var secStart = content.IndexOf("<SecurityConfig", StringComparison.OrdinalIgnoreCase);
        if (secStart >= 0)
        {
            var secEnd = content.IndexOf("</SecurityConfig>", secStart, StringComparison.OrdinalIgnoreCase);
            if (secEnd >= 0)
            {
                var secXml = content.Substring(secStart, secEnd - secStart + 17);
                config.SecurityConfig.EnableTls = ExtractBool(secXml, "enableTls");
            }
        }
        
        return config;
    }
    
    public Task<bool> ValidateAsync(SclConfiguration config)
    {
        // Basic validation
        if (string.IsNullOrEmpty(config.IedName))
        {
            return Task.FromResult(false);
        }
        
        return Task.FromResult(true);
    }
    
    private string ExtractValue(string xml, string startTag, string key, string? startQuote = null, string? endQuote = null)
    {
        var keyStart = xml.IndexOf(key, StringComparison.OrdinalIgnoreCase);
        if (keyStart < 0) return string.Empty;
        
        var valueStart = keyStart + key.Length;
        
        if (startQuote != null)
        {
            var quotePos = xml.IndexOf(startQuote, valueStart);
            if (quotePos >= 0)
            {
                valueStart = quotePos + 1;
            }
        }
        
        var valueEnd = xml.IndexOf('"', valueStart);
        if (valueEnd < 0) return string.Empty;
        
        return xml.Substring(valueStart, valueEnd - valueStart);
    }
    
    private bool ExtractBool(string xml, string key)
    {
        var keyStart = xml.IndexOf(key, StringComparison.OrdinalIgnoreCase);
        if (keyStart < 0) return false;
        
        var valueStart = keyStart + key.Length;
        var truePos = xml.IndexOf("true", valueStart, StringComparison.OrdinalIgnoreCase);
        if (truePos >= 0 && truePos < valueStart + 10)
        {
            return true;
        }
        
        return false;
    }
}
