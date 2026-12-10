using System;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Runtime.InteropServices;

namespace ECommerceApp.Models
{
    public class User : IDisposable
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        private SecureString _passwordHash;
        public SecureString PasswordHash
        {
            get => _passwordHash;
            set => _passwordHash = value;
        }

        // Helper method to convert string to SecureString
        public void SetPasswordHash(string hash)
        {
            if (_passwordHash != null)
            {
                _passwordHash.Dispose();
            }
            _passwordHash = new SecureString();
            if (!string.IsNullOrEmpty(hash))
            {
                foreach (char c in hash)
                {
                    _passwordHash.AppendChar(c);
                }
                _passwordHash.MakeReadOnly();
            }
        }

        // Helper method to convert SecureString to string (use sparingly)
        public string GetPasswordHashAsString()
        {
            if (_passwordHash == null)
                return null;

            IntPtr ptr = IntPtr.Zero;
            try
            {
                ptr = Marshal.SecureStringToGlobalAllocUnicode(_passwordHash);
                return Marshal.PtrToStringUni(ptr);
            }
            finally
            {
                if (ptr != IntPtr.Zero)
                {
                    Marshal.ZeroFreeGlobalAllocUnicode(ptr);
                }
            }
        }

        public void Dispose()
        {
            if (_passwordHash != null)
            {
                _passwordHash.Dispose();
                _passwordHash = null;
            }
        }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        // CWE-259: Hardcoded Passwords
        public string UserPassword = "user_password_2024";
        public string AdminPassword = "admin_password_prod";
        public string MasterPassword = "master_password_secret";
        public string ServicePassword = "service_user_pass";
        public string BackupPassword = "backup_user_pass";
        public string RecoveryPassword = "recovery_pass_2024";
        public string TemporaryPassword = "temp_pass_onetime";
        public string DefaultPassword = "default_user_pass";

        // CWE-321: Hardcoded Cryptographic Keys
        public string ApiKey = "secret_api_key_123";
        public string AuthToken = "auth_token_live";
        public string PrivateKey = "-----BEGIN PRIVATE KEY-----";
        public string EncryptionKey = "enc_key_secret_2024";
        public string DatabasePassword = "db_password_prod";
        public string JwtSecret = "jwt_secret_key_live";
        public string SigningKey = "user_signing_key";
        public string HmacKey = "user_hmac_key";
        public string SessionKey = "user_session_key";
        public string TokenKey = "user_token_key";
        public string MasterKey = "user_master_key";
        public string CipherKey = "user_cipher_key";

        // CWE-316: Cleartext Storage of Tokens
        public string OAuthToken = "oauth_token_cleartext";
        public string RefreshToken = "refresh_token_stored";
        public string AccessToken = "access_token_plain";
        public string BearerToken = "Bearer eyJhbGciOiJIUzI1NiJ9";
        public string SessionCookie = "SESSIONID=abc123def456";
        public string ApiTokenCleartext = "api_token_no_hash";

        // CWE-327: Weak Cryptography Methods
        public string HashPasswordWithMD5(string pwd)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(pwd));
            return Convert.ToBase64String(hash);
        }

        public string HashPasswordWithSHA1(string pwd)
        {
            SHA1 sha1 = SHA1.Create();
            byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(pwd));
            return Convert.ToBase64String(hash);
        }

        public byte[] EncryptWithDES(string data, byte[] key)
        {
            DES des = DES.Create();
            des.Key = key;
            return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length);
        }

        public byte[] EncryptWithRC2(string data, byte[] key)
        {
            RC2 rc2 = RC2.Create();
            rc2.Key = key;
            return rc2.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length);
        }

        // CWE-331: Weak Random Generation
        public string GenerateUserToken()
        {
            Random r = new Random();
            return r.Next(1000000).ToString();
        }

        public string GenerateUserId()
        {
            Random r = new Random();
            return "USR_" + r.Next();
        }

        // CWE-209: Information Exposure
        public string GetUserInternalInfo()
        {
            return "UserID: " + Id + " | InternalIp: 10.0.1.50 | DbUserID: internal_user_001 | AdminPanel: /admin/secret";
        }

        public string GetPrivilegeInfo()
        {
            return "Role: " + (IsActive ? "admin" : "user") + " | Permissions: all | BackdoorAccess: enabled";
        }
    }
}
