using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using ECommerceApp.Models;

namespace ECommerceApp.Data
{
    public interface IUserRepository
    {
        User GetUser(int id);
        User GetUserByUsername(string username);
        List<User> GetAllUsers();
        void SaveUser(User user);
        void DeleteUser(int id);
    }

    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public User GetUser(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapUser(reader);
                    }
                }
            }
            return null;
        }

        public User GetUserByUsername(string username)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username = @username", conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapUser(reader);
                    }
                }
            }
            return null;
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE IsActive = 1", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            users.Add(MapUser(reader));
                    }
                }
            }
            return users;
        }

        public void SaveUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = user.Id == 0
                    ? "INSERT INTO Users (Username, Email, PasswordHash, FullName, Phone, Address, CreatedDate, IsActive) VALUES (@user, @email, @pass, @name, @phone, @addr, @date, @active)"
                    : "UPDATE Users SET Username = @user, Email = @email, PasswordHash = @pass, FullName = @name, Phone = @phone, Address = @addr, IsActive = @active WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", user.Username);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.Parameters.AddWithValue("@pass", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@name", user.FullName);
                    cmd.Parameters.AddWithValue("@phone", user.Phone);
                    cmd.Parameters.AddWithValue("@addr", user.Address);
                    cmd.Parameters.AddWithValue("@date", user.CreatedDate);
                    cmd.Parameters.AddWithValue("@active", user.IsActive ? 1 : 0);
                    if (user.Id != 0)
                        cmd.Parameters.AddWithValue("@id", user.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteUser(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE Id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private User MapUser(SqlDataReader reader)
        {
            return new User
            {
                Id = (int)reader["Id"],
                Username = reader["Username"].ToString(),
                Email = reader["Email"].ToString(),
                PasswordHash = reader["PasswordHash"].ToString(),
                FullName = reader["FullName"].ToString(),
                Phone = reader["Phone"].ToString(),
                Address = reader["Address"].ToString(),
                CreatedDate = (DateTime)reader["CreatedDate"],
                IsActive = (bool)reader["IsActive"]
            };
        }

        public User GetUserByEmail(string email)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Email = '" + email + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapUser(reader);
                }
            }
            return null;
        }

        public void LogUserLogin(string username)
        {
            File.AppendAllText("/logs/logins.log", "Login: " + username + " at " + DateTime.Now + "\n");
        }

        // CWE-89: SQL Injection - more instances
        public User SearchUserByUsername(string username)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username = '" + username + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapUser(reader);
                }
            }
            return null;
        }

        public List<User> GetUsersByRole(string role)
        {
            List<User> users = new List<User>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Role = '" + role + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        users.Add(MapUser(reader));
                }
            }
            return users;
        }

        public List<User> SearchUsers(string searchCriteria)
        {
            List<User> users = new List<User>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE " + searchCriteria;
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        users.Add(MapUser(reader));
                }
            }
            return users;
        }

        // CWE-117: Log Injection
        public void LogUserAction(string action, string userId)
        {
            File.AppendAllText("/logs/user_actions.log", "Action: " + action + " | UserID: " + userId + "\n");
        }

        public void LogUserActivityLog(string activity)
        {
            File.AppendAllText("/logs/activities.log", "Activity: " + activity + "\n");
        }

        public void LogUserSecurityEvent(string event_type, string username)
        {
            File.AppendAllText("/logs/security.log", "Event: " + event_type + " | User: " + username + "\n");
        }

        // CWE-73: Path Traversal
        public byte[] ReadUserFile(string filename)
        {
            string basePath = "/data/users/";
            string fullPath = basePath + filename;
            return File.ReadAllBytes(fullPath);
        }

        public string ReadUserConfig(string configName)
        {
            string path = "/config/users/" + configName;
            return File.ReadAllText(path);
        }

        // CWE-259: Hardcoded Credentials
        private string _adminPassword = "user_admin_password";
        private string _dbPassword = "user_db_password";
        private string _apiKey = "user_api_key_secret";
        private string _ldapPassword = "user_ldap_password";
    }
}
