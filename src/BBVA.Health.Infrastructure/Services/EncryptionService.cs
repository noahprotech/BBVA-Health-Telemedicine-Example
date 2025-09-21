using AESGCM;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace BBVA.Health.Infrastructure.Services;

public class EncryptionService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EncryptionService> _logger;
    private readonly byte[] _key;

    public EncryptionService(IConfiguration configuration, ILogger<EncryptionService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        var keyString = _configuration["EncryptionSettings:Key"] ?? throw new ArgumentNullException("EncryptionSettings:Key");
        _key = Convert.FromBase64String(keyString);
    }

    public string Encrypt(string plainText)
    {
        try
        {
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            var nonce = new byte[12];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(nonce);
            }

            var cipherText = new byte[plainTextBytes.Length];
            var tag = new byte[16];

            AESGCM.AESGCM.Encrypt(_key, nonce, plainTextBytes, cipherText, tag);

            var result = new byte[nonce.Length + cipherText.Length + tag.Length];
            Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
            Buffer.BlockCopy(cipherText, 0, result, nonce.Length, cipherText.Length);
            Buffer.BlockCopy(tag, 0, result, nonce.Length + cipherText.Length, tag.Length);

            return Convert.ToBase64String(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error encrypting data");
            throw;
        }
    }

    public string Decrypt(string encryptedText)
    {
        try
        {
            var encryptedBytes = Convert.FromBase64String(encryptedText);
            
            var nonce = new byte[12];
            var cipherText = new byte[encryptedBytes.Length - 28];
            var tag = new byte[16];

            Buffer.BlockCopy(encryptedBytes, 0, nonce, 0, nonce.Length);
            Buffer.BlockCopy(encryptedBytes, nonce.Length, cipherText, 0, cipherText.Length);
            Buffer.BlockCopy(encryptedBytes, nonce.Length + cipherText.Length, tag, 0, tag.Length);

            var plainText = new byte[cipherText.Length];
            AESGCM.AESGCM.Decrypt(_key, nonce, cipherText, tag, plainText);

            return Encoding.UTF8.GetString(plainText);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error decrypting data");
            throw;
        }
    }

    public string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + _configuration["EncryptionSettings:Salt"]));
        return Convert.ToBase64String(hashedBytes);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        var hashedInput = HashPassword(password);
        return hashedInput == hashedPassword;
    }
}
