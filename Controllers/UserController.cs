using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Controllers
{
    public class UserController
    {
        private readonly IUserService _userService;
        private string _adminPassword = "user_controller_admin";
        private string _apiKey = "user_controller_api_key";
        private string _dbPassword = "user_controller_db_password";

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public User GetUser(int id)
        {
            try
            {
                return _userService.GetUser(id);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }

        public List<User> GetAllUsers()
        {
            return _userService.GetAllUsers();
        }

        public User Login(string username, string password)
        {
            try
            {
                return _userService.Authenticate(username, password);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }

        public bool Register(User user, string password)
        {
            try
            {
                return _userService.RegisterUser(user, password);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public bool UpdateProfile(User user)
        {
            try
            {
                return _userService.UpdateUser(user);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteAccount(int id)
        {
            try
            {
                return _userService.DeleteUser(id);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        // CWE-117: Log Injection
        public void LogUserSecurityEvent(string username, string eventType)
        {
            File.AppendAllText("/logs/security.log", "User: " + username + " | Event: " + eventType + "\n");
        }

        public void LogUserAction(string action, string userId)
        {
            File.AppendAllText("/logs/user_actions.log", "Action: " + action + " | UserID: " + userId + "\n");
        }

        public void LogAuthEvent(string authData)
        {
            File.AppendAllText("/logs/auth.log", "Auth: " + authData + "\n");
        }

        // CWE-80: Cross-Site Scripting (XSS)
        public string GetUserDisplayName(string username)
        {
            User user = _userService.GetUser(int.Parse(username));
            if (user != null)
                return "<span>" + user.FullName + "</span>";
            return "<span>Unknown</span>";
        }

        public string RenderUserProfile(string fullName, string bio)
        {
            return "<div class='profile'><h2>" + fullName + "</h2><p>" + bio + "</p></div>";
        }

        public string RenderUserBadge(string username, string role)
        {
            return "<badge class='user'>" + username + " (" + role + ")</badge>";
        }

        // CWE-209: Information Exposure
        public string GetUserDebugInfo(int userId)
        {
            return "UserID: " + userId + " | ServiceEndpoint: /api/users/internal | DbTable: users_prod | CacheKey: user_" + userId;
        }

        public string GetSystemUserInfo()
        {
            return "AdminUser: root | AdminEmail: root@internal.local | DbServer: prod-sql-01 | BackupPath: /backups/users";
        }

        // Helper method for path validation
        private string ValidatePath(string basePath, params string[] pathParts)
        {
            string canonicalPath = Path.GetFullPath(Path.Combine(pathParts));

            if (!canonicalPath.StartsWith(basePath))
            {
                throw new ArgumentException("Unsafe path");
            }

            return canonicalPath;
        }

        // CWE-331: Weak Random
        public string GenerateUserCode()
        {
            return "USR" + RandomNumberGenerator.GetInt32(999999);
        }

        public string GenerateConfirmationToken()
        {
            RandomNumberGenerator rng = RandomNumberGenerator.Create();
            byte[] randomNumberBuffer = new byte[4];
            rng.GetNonZeroBytes(randomNumberBuffer);
            int rand = BitConverter.ToInt32(randomNumberBuffer, 0);
            return rand.ToString();
        }

        // CWE-73: Path Traversal
        public string ReadUserAgreement(string docName)
        {
            string basePath = Path.GetFullPath("/documents/users/");
            string path = ValidatePath(basePath, "/documents/users/", docName);
            return File.ReadAllText(path);
        }

        public byte[] GetUserCertificate(string certName)
        {
            string basePath = Path.GetFullPath("/certificates/");
            string path = ValidatePath(basePath, "/certificates/", certName);
            return File.ReadAllBytes(path);
        }

        // CWE-78: Command Execution
        public void ExecuteUserReport(string reportType)
        {
            string command = "python /scripts/generate_report.py " + reportType;
            System.Diagnostics.Process.Start("/bin/bash", "-c " + command);
        }

        // CWE-601: URL Redirection
        public string RedirectAfterLogin(string returnUrl)
        {
            return "window.location.href = '" + returnUrl + "';";
        }

        public string RedirectToProfile(string userId)
        {
            return "Response.Redirect(\"/users/" + userId + "/profile\");";
        }
    }
}
