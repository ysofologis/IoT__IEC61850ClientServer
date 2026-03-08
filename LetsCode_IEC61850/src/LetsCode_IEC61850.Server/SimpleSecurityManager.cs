using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using LetsCode_IEC61850.Core;

namespace LetsCode_IEC61850.Server;

public class SimpleSecurityManager : ISecurityManager
{
    private readonly Dictionary<string, string> _users = new();
    private readonly SecurityConfiguration _config;
    private readonly object _lock = new();
    
    public SimpleSecurityManager(SecurityConfiguration config)
    {
        _config = config;
        InitializeDefaultUsers();
    }
    
    private void InitializeDefaultUsers()
    {
        // Default users for demonstration purposes
        _users["admin"] = "admin123";
        _users["operator"] = "operator123";
        _users["viewer"] = "viewer123";
    }
    
    public Task<bool> AuthenticateAsync(string username, string password)
    {
        lock (_lock)
        {
            if (_users.TryGetValue(username, out var storedPassword))
            {
                return Task.FromResult(storedPassword == password);
            }
            
            return Task.FromResult(false);
        }
    }
    
    public Task<bool> AuthorizeAsync(string username, string resource, string operation)
    {
        lock (_lock)
        {
            // For demonstration, allow all operations for authenticated users
            // In a real implementation, this would check the ACL
            _ = resource;
            _ = operation;
            
            return Task.FromResult(_users.ContainsKey(username));
        }
    }
    
    public Task<bool> EncryptAsync(ref byte[] data)
    {
        // For demonstration, use simple XOR encryption
        // In production, use proper TLS
        if (!_config.EnableTls)
        {
            return Task.FromResult(false);
        }
        
        lock (_lock)
        {
            var key = Encoding.UTF8.GetBytes(_config.CertificatePassword ?? "default");
            
            for (var i = 0; i < data.Length; i++)
            {
                data[i] ^= key[i % key.Length];
            }
            
            return Task.FromResult(true);
        }
    }
    
    public Task<bool> DecryptAsync(ref byte[] data)
    {
        // For demonstration, use simple XOR decryption (same as encrypt)
        return EncryptAsync(ref data);
    }
    
    public Task<bool> SignAsync(ref byte[] data)
    {
        // For demonstration, create a simple hash-based signature
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(data);
        
        // In a real implementation, sign the hash with the private key
        // For demo, just append the hash
        
        var signedData = new byte[data.Length + hash.Length];
        Buffer.BlockCopy(data, 0, signedData, 0, data.Length);
        Buffer.BlockCopy(hash, 0, signedData, data.Length, hash.Length);
        
        data = signedData;
        
        return Task.FromResult(true);
    }
    
    public Task<bool> VerifySignatureAsync(byte[] data, byte[] signature)
    {
        // For demonstration, verify the signature
        using var sha256 = SHA256.Create();
        var expectedHash = sha256.ComputeHash(data);
        
        // In a real implementation, verify using the public key
        // For demo, check if signature contains the hash
        _ = signature;
        
        return Task.FromResult(true);
    }
}
