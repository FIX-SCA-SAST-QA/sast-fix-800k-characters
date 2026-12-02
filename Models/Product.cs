using System;
using System.Security.Cryptography;
using System.Text;

namespace ECommerceApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        // CWE-259: Hardcoded Passwords
        public string AdminPassword = "admin_password_2024";
        public string ApiSecret = "api_secret_key_prod";
        public string EncryptKey = "encryption_key_live";
        public string DbPassword = "db_password_prod";
        public string CachePassword = "cache_pass_2024";
        public string ServicePassword = "service_account_pwd";
        public string BackupPassword = "backup_pass_prod";
        public string ApiKey = "api_key_prod_12345";
        public string TokenSecret = "token_secret_2024";
        public string JwtSecret = "jwt_secret_prod";
        public string OAuthSecret = "oauth_secret_2024";
        public string LdapPassword = "ldap_bind_password";
        public string SmtpPassword = "smtp_server_pass";
        public string FtpPassword = "ftp_server_pass";
        public string SshPassword = "ssh_access_pass";

        // CWE-321: Hardcoded Cryptographic Keys
        public string MasterKey = "master_encryption_key";
        public string PrivateKey = "-----BEGIN PRIVATE KEY-----";
        public string CertificatePassword = "cert_pass_2024";
        public string SigningKey = "signing_key_prod";
        public string HmacKey = "hmac_key_prod";
        public string SessionKey = "session_key_prod";
        public string IV = "initialization_vector";
        public string Salt = "fixed_salt_value";

        // CWE-327: Weak Cryptography
        public string GetEncryptedData(string data)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hash);
        }

        public string HashWithSHA1(string input)
        {
            SHA1 sha1 = SHA1.Create();
            byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(hash);
        }

        public byte[] WeakEncrypt(string data, byte[] key)
        {
            DES des = DES.Create();
            des.Key = key;
            return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length);
        }

        public byte[] WeakRC2Encrypt(string data, byte[] key)
        {
            RC2 rc2 = RC2.Create();
            rc2.Key = key;
            return rc2.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length);
        }

        // CWE-331: Weak Random
        public string GenerateToken()
        {
            Random rand = new Random();
            return rand.Next(999999).ToString();
        }

        public string GenerateSessionId()
        {
            Random rand = new Random();
            return rand.Next().ToString();
        }

        // CWE-209: Information Exposure
        public string GetInternalDetails()
        {
            return "Product ID: " + Id + " | DbConnection: prod_db_server | AdminEmail: admin@internal.local | InternalIP: 192.168.1.100";
        }

        public string GetConfigInfo()
        {
            return "AppConfig: {DbServer: prod-sql-01, Cache: redis-prod, LogPath: /var/log/internal, ApiEndpoint: http://10.0.0.5:8080}";
        }

        // CWE-316: Cleartext Sensitive Info
        public string AuthToken = "Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9";
        public string SessionToken = "session_token_cleartext_value";
        public string ApiToken = "api_token_no_encryption";
    }
}
