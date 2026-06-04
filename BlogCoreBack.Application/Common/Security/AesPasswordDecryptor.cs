using System.Security.Cryptography;
using System.Text;
using BlogCoreBack.Application.Abstractions.Security;
using BlogCoreBack.Application.Configuration;
using Microsoft.Extensions.Options;

namespace BlogCoreBack.Application.Common.Security;

public sealed class AesPasswordDecryptor(IOptions<AesSettings> options) : IPasswordDecryptor
{
    private readonly AesSettings _settings = options.Value;

    public string Decrypt(string encryptedBase64)
    {
        if (string.IsNullOrWhiteSpace(_settings.Key))
            throw new InvalidOperationException("La clave AES no está configurada.");

        var keyBytes = Encoding.UTF8.GetBytes(_settings.Key);
        var cipherTextBytes = Convert.FromBase64String(encryptedBase64);

        using var aes = Aes.Create();
        aes.Key = keyBytes;
        aes.IV = Encoding.UTF8.GetBytes(_settings.Iv);

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream(cipherTextBytes);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);

        return sr.ReadToEnd();
    }
}
