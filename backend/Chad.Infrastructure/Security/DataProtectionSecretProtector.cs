using System.Security.Cryptography;
using Chad.Application.Interfaces;
using Microsoft.AspNetCore.DataProtection;

namespace Chad.Infrastructure.Security;

public class DataProtectionSecretProtector : ISecretProtector
{
    private readonly IDataProtector  _protector;

    // O ASP.NET injeta o provider automaticamente (como um "inject" no Angular)
    public DataProtectionSecretProtector(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("ThirdPartyApiKeys.v1");
    }

    public string Protect(string plainText) => _protector.Protect(plainText);

    public string Unprotect(string cipherText)
    {
        try { return _protector.Unprotect(cipherText); }
        catch (CryptographicException)
        {
            throw new InvalidOperationException("API Key ilegível. Cadastre novamente.");
        }
    }
}
