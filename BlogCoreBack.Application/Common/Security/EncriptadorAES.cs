using System.Security.Cryptography;
using System.Text;

namespace BlogCoreBack.Application.Common.Security
{
    public static class EncriptadorAES
    {
        private const string Key = "0123456789ABCDEF0123456789ABCDEF";
        private static readonly byte[] Iv = Encoding.UTF8.GetBytes("0000000000000000"); 

        public static string Decrypt(string encryptedBase64)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(Key);
            byte[] cipherTextBytes = Convert.FromBase64String(encryptedBase64);

            using var aes = Aes.Create();
            aes.Key = keyBytes;
            aes.IV = Iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream(cipherTextBytes);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }
    }
}
