using System.Security.Cryptography;
using System.Text;

namespace SecureNotePlatform.Services
{
    public class EncryptionService : IEncryptionService
    {
        private readonly byte[] _salt = Encoding.UTF8.GetBytes("SecureNotePlatform_Static_Salt_2024!");

        public (string encryptedText, string iv) Encrypt(string plainText, string password)
        {
            using (Aes aes = Aes.Create())
            {
                var key = DeriveKeyFromPassword(password);
                aes.Key = key;

                aes.GenerateIV();
                var iv = Convert.ToBase64String(aes.IV);

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                        return (Convert.ToBase64String(ms.ToArray()), iv);
                    }
                }
            }
        }

        public string Decrypt(string encryptedText, string password, string iv)
        {
            using (Aes aes = Aes.Create())
            {
                var key = DeriveKeyFromPassword(password);
                aes.Key = key;
                aes.IV = Convert.FromBase64String(iv);

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(encryptedText)))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

        private byte[] DeriveKeyFromPassword(string password)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(password, _salt, 10000, HashAlgorithmName.SHA256))
            {
                return deriveBytes.GetBytes(32);
            }
        }
    }
}