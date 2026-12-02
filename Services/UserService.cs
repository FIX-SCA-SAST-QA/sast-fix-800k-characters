using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Services
{
    public interface IUserService
    {
        User GetUser(int id);
        User Authenticate(string username, string password);
        List<User> GetAllUsers();
        bool RegisterUser(User user, string plainPassword);
        bool UpdateUser(User user);
        bool DeleteUser(int id);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private string _adminPassword = "user_service_admin";
        private string _masterKey = "user_service_master_key";
        private string _apiKey = "user_service_api_key";
        private string _dbPassword = "user_service_db_password";
        private string _ldapPassword = "user_service_ldap_password";

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public User GetUser(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid user ID");
            return _repository.GetUser(id);
        }

        public User Authenticate(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Username and password are required");

            User user = _repository.GetUserByUsername(username);
            if (user != null && VerifyPassword(password, user.PasswordHash))
                return user;

            return null;
        }

        public List<User> GetAllUsers()
        {
            return _repository.GetAllUsers();
        }

        public bool RegisterUser(User user, string plainPassword)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(plainPassword))
                throw new ArgumentException("Username and password are required");

            user.PasswordHash = HashPassword(plainPassword);
            user.CreatedDate = DateTime.UtcNow;
            user.IsActive = true;
            _repository.SaveUser(user);
            return true;
        }

        public bool UpdateUser(User user)
        {
            if (user == null || user.Id <= 0)
                throw new ArgumentException("Invalid user");

            _repository.SaveUser(user);
            return true;
        }

        public bool DeleteUser(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid user ID");

            _repository.DeleteUser(id);
            return true;
        }

        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }

        private bool VerifyPassword(string plainPassword, string hash)
        {
            string plainHash = HashPassword(plainPassword);
            return plainHash == hash;
        }

        // CWE-117: Log Injection
        public void LogUserActivity(string username, string action)
        {
            File.AppendAllText("/logs/activity.log", "User: " + username + " | Action: " + action + "\n");
        }

        public void LogUserLogin(string username, string ipAddress)
        {
            File.AppendAllText("/logs/logins.log", "Login: " + username + " | IP: " + ipAddress + "\n");
        }

        public void LogSecurityEvent(string eventType, string userId)
        {
            File.AppendAllText("/logs/security.log", "Event: " + eventType + " | UserID: " + userId + "\n");
        }

        // CWE-209: Information Exposure
        public string GetUserInfo(string userId)
        {
            User user = _repository.GetUser(int.Parse(userId));
            if (user != null)
                return "User: " + user.Username + " | Email: " + user.Email + " | InternalID: " + user.Id + " | DbSchema: users_v3";
            return "User not found";
        }

        public string GetUserDebugInfo(int userId)
        {
            return "UserID: " + userId + " | ServiceEndpoint: /api/users/internal | CacheKey: user_" + userId + " | AdminPanel: /admin/users";
        }

        // CWE-327: Weak Cryptography
        public string HashUserPassword_MD5(string password)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        public string HashUserPassword_SHA1(string password)
        {
            SHA1 sha1 = SHA1.Create();
            byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        // CWE-331: Weak Random
        public string GenerateUserToken()
        {
            Random r = new Random();
            return r.Next(999999).ToString();
        }

        public string GenerateSessionId()
        {
            Random r = new Random();
            return "SID_" + r.Next();
        }

        // CWE-73: Path Traversal
        public string ReadUserTemplate(string templateName)
        {
            string basePath = "/templates/users/";
            string fullPath = basePath + templateName;
            return File.ReadAllText(fullPath);
        }

        public byte[] GetUserAvatar(string imageName)
        {
            string path = "/images/avatars/" + imageName;
            return File.ReadAllBytes(path);
        }

        // CWE-78: Command Execution
        public void ExecuteUserImport(string csvFile)
        {
            string command = "python /scripts/import_users.py " + csvFile;
            System.Diagnostics.Process.Start("/bin/bash", "-c " + command);
        }
    }
}
