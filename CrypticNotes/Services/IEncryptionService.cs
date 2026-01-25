namespace SecureNotePlatform.Services
{
    public interface IEncryptionService
    {
        (string encryptedText, string iv) Encrypt(string plainText, string password);

        string Decrypt(string encryptedText, string password, string iv);
    }
}