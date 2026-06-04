namespace BlogCoreBack.Application.Abstractions.Security;

public interface IPasswordDecryptor
{
    string Decrypt(string encryptedBase64);
}
