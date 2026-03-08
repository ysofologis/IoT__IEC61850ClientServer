using System;
using System.Collections.Generic;

namespace LetsCode_IEC61850.Core;

public enum UserRole
{
    Operator,
    Engineer,
    Viewer,
    Administrator
}

public class AccessControlEntry
{
    public string Resource { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool CanRead { get; set; } = true;
    public bool CanWrite { get; set; } = false;
    public bool CanExecute { get; set; } = false;
}

public class SecurityConfiguration
{
    public bool EnableTls { get; set; } = true;
    public int TlsVersion { get; set; } = 2; // TLS 1.2
    public string? CertificatePath { get; set; }
    public string? CertificatePassword { get; set; }
    public List<AccessControlEntry> Acl { get; } = new();
}

public interface ISecurityManager
{
    Task<bool> AuthenticateAsync(string username, string password);
    Task<bool> AuthorizeAsync(string username, string resource, string operation);
    Task<bool> EncryptAsync(ref byte[] data);
    Task<bool> DecryptAsync(ref byte[] data);
    Task<bool> SignAsync(ref byte[] data);
    Task<bool> VerifySignatureAsync(byte[] data, byte[] signature);
}
