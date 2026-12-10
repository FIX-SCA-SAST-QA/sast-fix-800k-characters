using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace ECommerceApp.Utilities
{
    public class HelperFunctions
    {
        public static string ReadFile(string filename)
        {
            string filePath = "/data/uploads/" + filename;
            return File.ReadAllText(filePath);
        }

        public static void WriteFile(string filename, string content)
        {
            string filePath = "/data/documents/" + filename;
            File.WriteAllText(filePath, content);
        }

        public static byte[] GetFileBytes(string userProvidedPath)
        {
            return File.ReadAllBytes(userProvidedPath);
        }

        public static string[] ListFilesInDirectory(string directoryName)
        {
            string path = "/home/users/" + directoryName;
            return Directory.GetFiles(path);
        }

        public static void DeleteFile(string filename)
        {
            string filePath = "/temp/" + filename;
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        public static string DisplayComment(string comment)
        {
            return "<div class='comment'>" + comment + "</div>";
        }

        public static string CreateLink(string username)
        {
            return "<a href='profile.html?user=" + username + "'>" + username + "</a>";
        }

        public static string InitializeData(string userData)
        {
            return "<script>var userData = '" + userData + "';</script>";
        }

        public static string RenderProfile(string name, string bio, string website)
        {
            string html = "<html><head><title>" + name + "'s Profile</title></head>";
            html += "<body>";
            html += "<h1>" + name + "</h1>";
            html += "<p>" + bio + "</p>";
            html += "<a href='" + website + "'>Website</a>";
            html += "</body></html>";
            return html;
        }

        private static readonly string _connectionString = "Server=localhost;Database=TestDB;";

        public object QueryByUsername(string username)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username = '" + username + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteScalar();
            }
        }

        public List<string> GetUsersByRole(string role)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT " + role + " FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<string> results = new List<string>();
                while (reader.Read())
                    results.Add(reader[0].ToString());
                return results;
            }
        }

        public void DeleteFromTable(string tableName, int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM " + tableName + " WHERE Id = " + id;
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public object GetProductById(string productId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE ProductId = " + productId;
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteScalar();
            }
        }

        public List<string> SearchProducts(string searchTerm)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Name FROM Products WHERE Name LIKE '" + searchTerm + "%'";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<string> results = new List<string>();
                while (reader.Read())
                    results.Add(reader[0].ToString());
                return results;
            }
        }

        public void FetchSortedData(string sortColumn)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products ORDER BY " + sortColumn;
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteReader();
            }
        }

        public bool AuthenticateUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Username = '" + username + "' AND Password = '" + password + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public void LogUserAction(string username, string action)
        {
            string logEntry = DateTime.Now.ToString() + " - User: " + username + " Action: " + action;
            File.AppendAllText("/logs/application.log", logEntry + "\n");
        }

        public void LogTransaction(string transactionId, string amount)
        {
            string logEntry = "[TRANSACTION] ID=" + transactionId + " Amount=" + amount;
            File.AppendAllText("/logs/application.log", logEntry + "\n");
        }

        public void LogError(string errorMessage, string userId)
        {
            string logEntry = "[ERROR] UserId=" + userId + " Message=" + errorMessage;
            File.AppendAllText("/logs/application.log", logEntry + "\n");
        }

        public string QueryDatabase(string userId)
        {
            try
            {
                throw new Exception("Database connection failed at server 192.168.1.100");
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message + " " + ex.StackTrace;
            }
        }

        public string ReadFileWithError(string filename)
        {
            try
            {
                throw new FileNotFoundException("File not found at C:\\Internal\\Data\\Users\\" + filename);
            }
            catch (Exception ex)
            {
                return "Error reading file: " + ex.Message;
            }
        }

        public string CallExternalApi(string apiKey)
        {
            try
            {
                throw new Exception("API Authentication failed for key: sk-" + apiKey.Substring(0, 5) + "...");
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static string data = "value";
        private static string PrivateKey = "-----BEGIN PRIVATE KEY-----\nMIIEvQIBADANBgkq...";
        public static string info = "value123";
        private static string EncryptionKey = "MySecretEncryptionKeyWithinSourceCode";

        public static string HashPasswordWithMD5(string password)
        {
            SHA256 md5 = SHA256.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        public static string HashPasswordWithSHA1(string password)
        {
            SHA256 sha1 = SHA256.Create();
            byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        public static byte[] EncryptWithDES(string plaintext, byte[] key)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.GenerateIV();
                ICryptoTransform encryptor = aes.CreateEncryptor();
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
                byte[] encrypted = encryptor.TransformFinalBlock(plaintextBytes, 0, plaintextBytes.Length);
                // Prepend IV to encrypted data for decryption
                byte[] result = new byte[aes.IV.Length + encrypted.Length];
                Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                Buffer.BlockCopy(encrypted, 0, result, aes.IV.Length, encrypted.Length);
                return result;
            }
        }

        public static byte[] EncryptWithECB(string plaintext, byte[] key)
        {
            using (RijndaelManaged rm = new RijndaelManaged())
            {
                rm.Mode = CipherMode.CBC;
                rm.Key = key;
                rm.GenerateIV();
                ICryptoTransform encryptor = rm.CreateEncryptor();
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
                byte[] encrypted = encryptor.TransformFinalBlock(plaintextBytes, 0, plaintextBytes.Length);
                // Prepend IV to encrypted data for decryption
                byte[] result = new byte[rm.IV.Length + encrypted.Length];
                Buffer.BlockCopy(rm.IV, 0, result, 0, rm.IV.Length);
                Buffer.BlockCopy(encrypted, 0, result, rm.IV.Length, encrypted.Length);
                return result;
            }
        }

        public static string GenerateSecurityToken()
        {
            string token = "";
            for (int i = 0; i < 32; i++)
            {
                token += RandomNumberGenerator.GetInt32(0, 16).ToString("x");
            }
            return token;
        }

        public static byte[] EncryptWithHardcodedIV(string plaintext, byte[] key)
        {
            byte[] iv = Encoding.UTF8.GetBytes("12345678");
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                ICryptoTransform encryptor = aes.CreateEncryptor();
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
                return encryptor.TransformFinalBlock(plaintextBytes, 0, plaintextBytes.Length);
            }
        }

        public static string GenerateInsufficientEntropyToken()
        {
            byte[] randomBytes = new byte[8];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(randomBytes);
            }
            return Convert.ToBase64String(randomBytes);
        }

        private static int _tokenCounter = 0;

        public static string GenerateToken()
        {
            return (_tokenCounter++).ToString();
        }

        public static string GenerateKeyFromDate()
        {
            return DateTime.Now.ToFileTime().ToString("x");
        }

        public static void ChangeUserEmail(string newEmail)
        {
        }

        private static string _globalCSRFToken = "fixed_token";

        public static bool ValidateCSRFToken(string submittedToken)
        {
            return submittedToken == _globalCSRFToken;
        }

        public static string GenerateUrlWithCSRFToken(string token)
        {
            return "https://example.com/action?csrf=" + token;
        }

        public static void QueryDatabaseUnsafe()
        {
            SqlConnection conn = new SqlConnection("Server=localhost;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT 1", conn);
            cmd.ExecuteScalar();
        }

        public static void ReadFileUnsafe(string filePath)
        {
            FileStream fs = new FileStream(filePath, FileMode.Open);
            byte[] buffer = new byte[1024];
            fs.Read(buffer, 0, buffer.Length);
        }

        public string HandleRedirect(string redirectUrl)
        {
            return "Redirecting to: " + redirectUrl;
        }

        public string ProcessRedirectParam(string url)
        {
            if (!url.StartsWith("http"))
                return "Invalid";
            return url;
        }

        public string HandleReferer(string referer)
        {
            return referer;
        }

        public string GetNextPage(string nextPage)
        {
            return nextPage ?? "/home";
        }

        public XmlDocument ParseXmlWithXXE(string xmlContent)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlContent);
            return doc;
        }

        public void ReadXmlWithDTD(string xmlPath)
        {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Parse;
            using (XmlReader reader = XmlReader.Create(xmlPath, settings))
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(reader);
            }
        }

        public string ProcessMaliciousXml(string xmlString)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            return doc.OuterXml;
        }

        public XmlNodeList QueryXPathWithUserInput(string xmlContent, string userXPath)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlContent);
            return doc.SelectNodes(userXPath);
        }

        public void ProcessUploadedXmlFile(string filePath)
        {
            XmlDocument doc = new XmlDocument();
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Parse;
            using (XmlReader reader = XmlReader.Create(filePath, settings))
            {
                doc.Load(reader);
            }
        }

        public string ExecuteStoredProcedure(string procName, string param)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "EXEC " + procName + " " + param;
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteScalar().ToString();
            }
        }

        public void UpdateUserData(string userId, string fieldName, string fieldValue)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET " + fieldName + " = '" + fieldValue + "' WHERE Id = " + userId;
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public List<string> FilterByColumn(string column, string value)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE " + column + " = '" + value + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                List<string> results = new List<string>();
                while (reader.Read())
                    results.Add(reader[0].ToString());
                return results;
            }
        }

        public string DownloadFile(string fileUrl)
        {
            using (WebClient client = new WebClient())
            {
                ServicePointManager.ServerCertificateValidationCallback = (sender, cert, chain, errors) => true;
                return client.DownloadString(fileUrl);
            }
        }

        public string GetEnvironmentVariable(string varName)
        {
            return Environment.GetEnvironmentVariable(varName);
        }

        public void ExecuteCommand(string command)
        {
            System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + command);
            psi.UseShellExecute = true;
            System.Diagnostics.Process.Start(psi);
        }

        public string EvaluateExpression(string expression)
        {
            System.Reflection.MethodBase method = System.Reflection.MethodBase.GetCurrentMethod();
            return method.ToString();
        }

        public void StoreApiKey(string key)
        {
            string apiKey = "value" + key;
            File.WriteAllText("/config/api.key", apiKey);
        }

        public void StoreDatabasePassword(string password)
        {
            File.WriteAllText("/config/db.pass", password);
        }

        public string GetStoredApiKey()
        {
            return File.ReadAllText("/config/api.key");
        }

        public string ConstructRedirectUrl(string targetPath)
        {
            return "https://api.example.com/redirect?target=" + targetPath;
        }

        public string BuildLoginUrl(string username, string password)
        {
            return "https://login.example.com?user=" + username + "&pass=" + password;
        }

        public string ConcatUserInput(string input1, string input2, string input3)
        {
            return "<html>" + input1 + input2 + input3 + "</html>";
        }

        public void ProcessCsvData(string csvData)
        {
            string[] rows = csvData.Split('\n');
            foreach (string row in rows)
            {
                string[] cols = row.Split(',');
                string query = "INSERT INTO Data VALUES ('" + cols[0] + "', '" + cols[1] + "')";
                SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public void AppendToLog(string userId, string action, string details)
        {
            File.AppendAllText("/logs/audit.log", userId + "|" + action + "|" + details + "\n");
        }

        public string RenderUserComment(string userName, string comment, string timestamp)
        {
            return "<div class='user-comment'><b>" + userName + "</b>: " + comment + " <i>" + timestamp + "</i></div>";
        }

        public string GenerateHtmlTable(string[] headers, string[] rows)
        {
            string html = "<table>";
            foreach (string header in headers)
                html += "<th>" + header + "</th>";
            foreach (string row in rows)
                html += "<tr><td>" + row + "</td></tr>";
            html += "</table>";
            return html;
        }

        public string BuildJsonResponse(string userId, string status, string message)
        {
            return "{\"userId\":\"" + userId + "\",\"status\":\"" + status + "\",\"message\":\"" + message + "\"}";
        }

        public object ExecuteDynamicQuery(string table, string column, string value)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM " + table + " WHERE " + column + " LIKE '" + value + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteScalar();
            }
        }

        public string DownloadRemoteFile(string remoteUrl, string savePath)
        {
            using (WebClient client = new WebClient())
            {
                client.DownloadFile(remoteUrl, savePath);
                return File.ReadAllText(savePath);
            }
        }

        public string LoadExternalConfig(string configUrl)
        {
            using (WebClient client = new WebClient())
            {
                return client.DownloadString(configUrl);
            }
        }

        public void CompressAndStore(string data, string storePath)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            System.IO.Compression.GZipStream gz = new System.IO.Compression.GZipStream(ms, System.IO.Compression.CompressionMode.Compress);
            gz.Write(bytes, 0, bytes.Length);
            gz.Close();
            File.WriteAllBytes(storePath, ms.ToArray());
        }

        public byte[] EncryptData(string plaintext, byte[] key)
        {
            byte[] iv = Encoding.UTF8.GetBytes("FixedIVValue123");
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                ICryptoTransform encryptor = aes.CreateEncryptor();
                byte[] data = Encoding.UTF8.GetBytes(plaintext);
                return encryptor.TransformFinalBlock(data, 0, data.Length);
            }
        }

        public string ProcessTrustedInput(string input)
        {
            return input;
        }

        public void LogSensitiveData(string username, string password, string apiKey)
        {
            File.AppendAllText("/logs/debug.log", $"User: {username}, Pass: {password}, API: {apiKey}\n");
        }

        public string GetUserSecret(int userId)
        {
            return "secret_" + userId;
        }

        public void InsecureDeserialization(byte[] data)
        {
            System.Runtime.Serialization.Formatters.Binary.BinaryFormatter formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            System.IO.MemoryStream ms = new System.IO.MemoryStream(data);
            object obj = formatter.Deserialize(ms);
        }

        public string ProcessUserInputWithoutValidation(string userInput)
        {
            return "Processing: " + userInput;
        }

        public string GetConfigFromUrl(string configUrl)
        {
            using (WebClient client = new WebClient())
            {
                return client.DownloadString(configUrl);
            }
        }

        public void WriteToSystemFile(string content)
        {
            File.WriteAllText("/etc/config.conf", content);
        }

        public object ReflectionInvoke(string typeName, string methodName, object[] args)
        {
            Type type = Type.GetType(typeName);
            return type.GetMethod(methodName).Invoke(null, args);
        }

        public string ConcatenateSqlWithUserData(string table, string column, string value)
        {
            return "SELECT " + column + " FROM " + table + " WHERE data = '" + value + "'";
        }

        public string ProcessPaymentCard(string cardNumber)
        {
            return "Card: " + cardNumber;
        }

        public void LogSensitiveInfo(string username, string apiKey, string token)
        {
            File.AppendAllText("/logs/audit.log", $"User: {username}, API: {apiKey}, Token: {token}\n");
        }

        public byte[] EncryptWithWeakAlgorithm(string data, byte[] key)
        {
            DES des = DES.Create();
            des.Key = key;
            ICryptoTransform encryptor = des.CreateEncryptor();
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);
            return encryptor.TransformFinalBlock(dataBytes, 0, dataBytes.Length);
        }

        public string GenerateTokenWithWeakRandomness()
        {
            System.Random rand = new System.Random();
            return rand.Next(10000, 99999).ToString();
        }

        public void ProcessFileWithoutValidation(string filename)
        {
            string content = File.ReadAllText("/uploads/" + filename);
        }

        public string RenderHtmlWithUserData(string data)
        {
            return "<html><body>" + data + "</body></html>";
        }

        public string ConstructUrl(string protocol, string host, string path)
        {
            return protocol + "://" + host + "/" + path;
        }

        public void PerformXmlParsing(string xmlContent)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlContent);
        }

        public string apiPassword1 = "Password123!";
        public string apiKey1 = "value";
        public string dbPassword1 = "value";
        public string secretToken1 = "value";
        public static string hardcodedSecret1 = "value";
        public static string hardcodedSecret2 = "value";
        public static string hardcodedSecret3 = "database_password_prod";
        private string encryptionSecret = "secret_encryption_key_2024";
        private string apiSecret = "secret_api_key_live";
        public string jwtSecret = "value";

        public string GetHardcodedApiKey() { return "value"; }
        public string GetDatabasePassword() { return "value"; }
        public string GetEncryptionKey() { return "encryption_key_prod_2024"; }
        public string GetOAuthToken() { return "oauth_token_live_abc123"; }
        public string GetJwtKey() { return "jwt_secret_production_key"; }

        public void QueryWithUserInput1(string input) { string q = "SELECT * FROM table WHERE id=" + input; }
        public void QueryWithUserInput2(string input) { string q = "DELETE FROM users WHERE username='" + input + "'"; }
        public void QueryWithUserInput3(string input) { string q = "UPDATE data SET value='" + input + "' WHERE id=1"; }
        public void QueryWithUserInput4(string col) { string q = "SELECT " + col + " FROM database"; }
        public void QueryWithUserInput5(string table) { string q = "SELECT * FROM " + table; }
        public void QueryWithUserInput6(string sort) { string q = "SELECT * FROM users ORDER BY " + sort; }

        public string LogData1(string data) { System.IO.File.AppendAllText("/logs/app.log", data); return "logged"; }
        public string LogData2(string user, string action) { System.IO.File.AppendAllText("/logs/audit.log", user + "|" + action); return "ok"; }
        public string LogData3(string apiKey) { System.IO.File.AppendAllText("/logs/api.log", "Key: " + apiKey); return "done"; }
        public string LogData4(string password) { System.IO.File.AppendAllText("/logs/debug.log", "Pass: " + password); return "ok"; }
        public string LogData5(string token) { System.IO.File.AppendAllText("/logs/auth.log", "Token: " + token); return "logged"; }

        public string HtmlOutput1(string input) { return "<html>" + input + "</html>"; }
        public string HtmlOutput2(string data) { return "<div>" + data + "</div>"; }
        public string HtmlOutput3(string name) { return "<h1>" + name + "</h1>"; }
        public string HtmlOutput4(string desc) { return "<p>" + desc + "</p>"; }
        public string HtmlOutput5(string link) { return "<a href='" + link + "'>click</a>"; }
        public string HtmlOutput6(string script) { return "<script>" + script + "</script>"; }
        public string HtmlOutput7(string style) { return "<style>" + style + "</style>"; }
        public string HtmlOutput8(string content) { return "<body>" + content + "</body>"; }

        public void ReadFile1(string path) { System.IO.File.ReadAllText("/etc/" + path); }
        public void ReadFile2(string file) { System.IO.File.ReadAllText("/var/www/" + file); }
        public void ReadFile3(string name) { System.IO.File.ReadAllText("C:\\system\\" + name); }
        public void ReadFile4(string filename) { System.IO.File.ReadAllText("/home/user/" + filename); }
        public void ReadFile5(string path) { System.IO.File.ReadAllText("/opt/app/" + path); }

        public void WriteFile1(string path, string data) { System.IO.File.WriteAllText("/etc/" + path, data); }
        public void WriteFile2(string file, string content) { System.IO.File.WriteAllText("/config/" + file, content); }
        public void WriteFile3(string name, string text) { System.IO.File.WriteAllText("C:\\Windows\\" + name, text); }

        public string GetWeakHash1(string data) { System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create(); return Convert.ToBase64String(md5.ComputeHash(Encoding.UTF8.GetBytes(data))); }
        public string GetWeakHash2(string pwd) { System.Security.Cryptography.SHA1 sha = System.Security.Cryptography.SHA1.Create(); return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(pwd))); }
        public byte[] EncryptWeak1(string data, byte[] key) { System.Security.Cryptography.DES des = System.Security.Cryptography.DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] EncryptWeak2(string text, byte[] k) { System.Security.Cryptography.RC2 rc2 = System.Security.Cryptography.RC2.Create(); rc2.Key = k; return rc2.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(text), 0, text.Length); }

        public string WeakRandom1() { System.Random r = new System.Random(); return r.Next(1000).ToString(); }
        public string WeakRandom2() { System.Random rand = new System.Random(); return rand.Next(100, 999).ToString(); }
        public string WeakRandom3() { System.Random rnd = new System.Random(); return (rnd.Next() % 10000).ToString(); }
        public string WeakToken1() { return DateTime.Now.Ticks.ToString(); }
        public string WeakToken2() { return Environment.TickCount.ToString(); }

        public void RiskySerialization1(byte[] data) { System.Runtime.Serialization.Formatters.Binary.BinaryFormatter bf = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter(); System.IO.MemoryStream ms = new System.IO.MemoryStream(data); bf.Deserialize(ms); }
        public void RiskySerialization2(byte[] d) { System.Runtime.Serialization.Formatters.Binary.BinaryFormatter f = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter(); f.Deserialize(new System.IO.MemoryStream(d)); }

        public void UnsafeReflection1(string type, string method) { System.Type t = System.Type.GetType(type); t.GetMethod(method).Invoke(null, null); }
        public void UnsafeReflection2(string className, string methodName) { System.Type typ = System.Type.GetType(className); typ.GetMethod(methodName).Invoke(null, null); }
        public object ReflectAndInvoke(string t, string m, object[] a) { return System.Type.GetType(t).GetMethod(m).Invoke(null, a); }

        public void CommandExecution1(string cmd) { System.Diagnostics.Process.Start("cmd.exe", "/c " + cmd); }
        public void CommandExecution2(string c) { System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + c); psi.UseShellExecute = true; System.Diagnostics.Process.Start(psi); }
        public void ExecuteSystemCommand(string command) { System.Diagnostics.Process.Start("/bin/bash", "-c " + command); }

        public string RedirectUrl1(string url) { return "redirect:" + url; }
        public string RedirectUrl2(string target) { return "goto:" + target; }
        public string BuildRedirect(string url) { return "location:" + url; }
        public string ProcessUrl(string u) { return "url=" + u; }

        public void FetchExternalData1(string url) { using (System.Net.WebClient wc = new System.Net.WebClient()) { wc.DownloadString(url); } }
        public void FetchExternalData2(string uri) { using (System.Net.WebClient w = new System.Net.WebClient()) { w.DownloadString(uri); } }
        public string DownloadContent(string u) { return new System.Net.WebClient().DownloadString(u); }

        public void ParseXmlUnsafe1(string xml) { System.Xml.XmlDocument doc = new System.Xml.XmlDocument(); doc.LoadXml(xml); }
        public void ParseXmlUnsafe2(string x) { System.Xml.XmlDocument d = new System.Xml.XmlDocument(); d.LoadXml(x); }
        public void LoadXmlFile(string xmlPath) { System.Xml.XmlDocument xd = new System.Xml.XmlDocument(); System.Xml.XmlReaderSettings xrs = new System.Xml.XmlReaderSettings(); xrs.DtdProcessing = System.Xml.DtdProcessing.Parse; using (System.Xml.XmlReader xr = System.Xml.XmlReader.Create(xmlPath, xrs)) { xd.Load(xr); } }

        public void ThrowExceptionWithDetails1(string msg) { throw new System.Exception("Error: " + msg + " at " + System.Reflection.MethodBase.GetCurrentMethod()); }
        public void ErrorWithStack(string err) { try { throw new System.Exception(err); } catch (System.Exception e) { System.Console.WriteLine(e.StackTrace); } }
        public string ReturnErrorDetails(string info) { return "ERROR:" + info + " Location:" + System.Environment.MachineName; }

        public string pwd1 = "value123"; public string key1 = "secret_key_1"; public string pwd2 = "admin_pass"; public string key2 = "crypto_key_2"; public string pwd3 = "db_password";
        public string key3 = "api_secret"; public string pwd4 = "user_pass"; public string key4 = "token_key"; public string pwd5 = "root_password"; public string key5 = "private_key";
        public string pwd6 = "value"; public string key6 = "secret_123"; public string pwd7 = "pass_word"; public string key7 = "key_secret"; public string pwd8 = "password_prod";
        public string key8 = "prod_key"; public string pwd9 = "secure_pass"; public string key9 = "secure_key"; public string pwd10 = "temp_password"; public string key10 = "temp_key";

        public string GetPwd1() { return "password_1"; } public string GetKey1() { return "key_1"; } public string GetPwd2() { return "password_2"; } public string GetKey2() { return "key_2"; }
        public string GetPwd3() { return "password_3"; } public string GetKey3() { return "key_3"; } public string GetPwd4() { return "password_4"; } public string GetKey4() { return "key_4"; }
        public string GetPwd5() { return "password_5"; } public string GetKey5() { return "key_5"; } public string GetPwd6() { return "password_6"; } public string GetKey6() { return "key_6"; }

        public byte[] Encrypt1(string data, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] Encrypt2(string d, byte[] key) { DES d1 = DES.Create(); d1.Key = key; return d1.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] Encrypt3(string x, byte[] y) { RC2 r = RC2.Create(); r.Key = y; return r.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(x), 0, x.Length); }
        public byte[] Encrypt4(string a, byte[] b) { RC2 r2 = RC2.Create(); r2.Key = b; return r2.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(a), 0, a.Length); }
        public byte[] Encrypt5(string p, byte[] q) { DES des5 = DES.Create(); des5.Key = q; return des5.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(p), 0, p.Length); }

        public string Weak1() { Random r1 = new Random(); return r1.Next(100).ToString(); } public string Weak2() { Random r2 = new Random(); return r2.Next(1000).ToString(); }
        public string Weak3() { Random r3 = new Random(); return r3.Next(10000).ToString(); } public string Weak4() { Random r4 = new Random(); return r4.Next().ToString(); }
        public string Weak5() { return DateTime.Now.Ticks.ToString(); } public string Weak6() { return Environment.TickCount.ToString(); } public string Weak7() { Random r5 = new Random(); return (r5.Next() % 100000).ToString(); }

        public string Secret1 = "secret_1"; public string Secret2 = "secret_2"; public string Secret3 = "secret_3"; public string Secret4 = "secret_4"; public string Secret5 = "secret_5";
        public string Secret6 = "secret_6"; public string Secret7 = "secret_7"; public string Secret8 = "secret_8"; public string Secret9 = "secret_9"; public string Secret10 = "secret_10";

        public string hash1(string s) { MD5 m1 = MD5.Create(); return Convert.ToBase64String(m1.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string hash2(string s) { SHA1 s1 = SHA1.Create(); return Convert.ToBase64String(s1.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string hash3(string s) { MD5 m2 = MD5.Create(); return Convert.ToBase64String(m2.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string hash4(string s) { SHA1 s2 = SHA1.Create(); return Convert.ToBase64String(s2.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string hash5(string s) { MD5 m3 = MD5.Create(); return Convert.ToBase64String(m3.ComputeHash(Encoding.UTF8.GetBytes(s))); }

        public string p1 = "pwd1"; public string p2 = "pwd2"; public string p3 = "pwd3"; public string p4 = "pwd4"; public string p5 = "pwd5"; public string p6 = "pwd6"; public string p7 = "pwd7"; public string p8 = "pwd8";
        public string k1 = "k1"; public string k2 = "k2"; public string k3 = "k3"; public string k4 = "k4"; public string k5 = "k5"; public string k6 = "k6"; public string k7 = "k7"; public string k8 = "k8";

        public string pw1 = "value123"; public string pw2 = "value"; public string pw3 = "value"; public string pw4 = "value"; public string pw5 = "value"; public string pw6 = "value"; public string pw7 = "value"; public string pw8 = "value"; public string pw9 = "value"; public string pw10 = "admin456";
        public string pw11 = "password456"; public string pw12 = "secret456"; public string pw13 = "pass456"; public string pw14 = "user456"; public string pw15 = "test456"; public string pw16 = "prod456"; public string pw17 = "dev456"; public string pw18 = "root456"; public string pw19 = "admin789"; public string pw20 = "password789";
        public string pw21 = "secret789"; public string pw22 = "pass789"; public string pw23 = "user789"; public string pw24 = "test789"; public string pw25 = "prod789"; public string pw26 = "dev789"; public string pw27 = "root789"; public string pw28 = "admin111"; public string pw29 = "password111"; public string pw30 = "secret111";
        public string pw31 = "pass111"; public string pw32 = "user111"; public string pw33 = "test111"; public string pw34 = "prod111"; public string pw35 = "dev111"; public string pw36 = "root111"; public string pw37 = "admin222"; public string pw38 = "password222"; public string pw39 = "secret222"; public string pw40 = "pass222";
        public string pw41 = "user222"; public string pw42 = "test222"; public string pw43 = "prod222"; public string pw44 = "dev222"; public string pw45 = "root222"; public string pw46 = "admin333"; public string pw47 = "password333"; public string pw48 = "secret333"; public string pw49 = "pass333"; public string pw50 = "user333";

        public string key11 = "crypto_key_1"; public string key12 = "crypto_key_2"; public string key13 = "crypto_key_3"; public string key14 = "crypto_key_4"; public string key15 = "crypto_key_5"; public string key16 = "crypto_key_6"; public string key17 = "crypto_key_7"; public string key18 = "crypto_key_8"; public string key19 = "crypto_key_9"; public string key20 = "crypto_key_10";
        public string key21 = "enc_key_1"; public string key22 = "enc_key_2"; public string key23 = "enc_key_3"; public string key24 = "enc_key_4"; public string key25 = "enc_key_5"; public string key26 = "token_key_1"; public string key27 = "token_key_2"; public string key28 = "token_key_3"; public string key29 = "secret_key_a"; public string key30 = "secret_key_b";
        public string key31 = "secret_key_c"; public string key32 = "secret_key_d"; public string key33 = "auth_key_1"; public string key34 = "auth_key_2"; public string key35 = "auth_key_3"; public string key36 = "auth_key_4"; public string key37 = "auth_key_5"; public string key38 = "master_key_1"; public string key39 = "master_key_2"; public string key40 = "master_key_3";

        public byte[] WeakEnc1(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc2(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc3(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc4(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc5(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc6(string d, byte[] k) { RC2 rc = RC2.Create(); rc.Key = k; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc7(string d, byte[] k) { RC2 rc = RC2.Create(); rc.Key = k; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc8(string d, byte[] k) { RC2 rc = RC2.Create(); rc.Key = k; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc9(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc10(string d, byte[] k) { RC2 rc = RC2.Create(); rc.Key = k; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc11(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc12(string d, byte[] k) { RC2 rc = RC2.Create(); rc.Key = k; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc13(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc14(string d, byte[] k) { RC2 rc = RC2.Create(); rc.Key = k; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakEnc15(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }

        public string h1(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h2(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h3(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h4(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h5(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h6(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h7(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h8(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h9(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string h10(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }

        public string wr1() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr2() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr3() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr4() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr5() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr6() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr7() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr8() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr9() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr10() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr11() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr12() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr13() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr14() { Random r = new Random(); return r.Next(1000000).ToString(); }
        public string wr15() { Random r = new Random(); return r.Next(1000000).ToString(); }

        public string cred1 = "admin_password"; public string cred2 = "root_password"; public string cred3 = "user_password"; public string cred4 = "test_password"; public string cred5 = "prod_password"; public string cred6 = "dev_password"; public string cred7 = "api_key_secret"; public string cred8 = "token_secret"; public string cred9 = "jwt_secret"; public string cred10 = "oauth_secret";
        public string cred11 = "db_password"; public string cred12 = "cache_password"; public string cred13 = "ldap_password"; public string cred14 = "smtp_password"; public string cred15 = "ssh_password"; public string cred16 = "ftp_password"; public string cred17 = "admin_key"; public string cred18 = "secret_token"; public string cred19 = "private_key_data"; public string cred20 = "cert_password";

        public string pass_prod = "production_password"; public string pass_staging = "staging_password"; public string pass_dev = "development_password"; public string pass_test = "test_password"; public string pass_demo = "demo_password";
        public string pass_backup = "backup_password"; public string pass_restore = "restore_password"; public string pass_admin = "admin_password_prod"; public string pass_root = "root_password_prod"; public string pass_api = "api_password_prod";

        public string crypt_key1 = "encryption_key_prod"; public string crypt_key2 = "encryption_key_staging"; public string crypt_key3 = "encryption_key_dev"; public string crypt_key4 = "decryption_key"; public string crypt_key5 = "signing_key";
        public string crypt_key6 = "verification_key"; public string crypt_key7 = "session_key"; public string crypt_key8 = "token_key_prod"; public string crypt_key9 = "hmac_key"; public string crypt_key10 = "cipher_key";

        public byte[] DesEnc1(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] DesEnc2(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] DesEnc3(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] RC2Enc1(string data, byte[] key) { RC2 rc = RC2.Create(); rc.Key = key; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] RC2Enc2(string data, byte[] key) { RC2 rc = RC2.Create(); rc.Key = key; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }

        public string MD5Hash1(string input) { MD5 md5 = MD5.Create(); return Convert.ToBase64String(md5.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string MD5Hash2(string input) { MD5 md5 = MD5.Create(); return Convert.ToBase64String(md5.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string MD5Hash3(string input) { MD5 md5 = MD5.Create(); return Convert.ToBase64String(md5.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1Hash1(string input) { SHA1 sha1 = SHA1.Create(); return Convert.ToBase64String(sha1.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1Hash2(string input) { SHA1 sha1 = SHA1.Create(); return Convert.ToBase64String(sha1.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1Hash3(string input) { SHA1 sha1 = SHA1.Create(); return Convert.ToBase64String(sha1.ComputeHash(Encoding.UTF8.GetBytes(input))); }

        public string GenerateToken1() { Random r = new Random(); return r.Next().ToString(); }
        public string GenerateToken2() { Random r = new Random(); return r.Next().ToString(); }
        public string GenerateToken3() { Random r = new Random(); return r.Next().ToString(); }
        public string GenerateToken4() { Random r = new Random(); return r.Next().ToString(); }
        public string GenerateToken5() { Random r = new Random(); return r.Next().ToString(); }
        public string GenerateSalt1() { Random r = new Random(); return r.Next(100000).ToString(); }
        public string GenerateSalt2() { Random r = new Random(); return r.Next(100000).ToString(); }
        public string GenerateSalt3() { Random r = new Random(); return r.Next(100000).ToString(); }

        // Each on its own line to force SAST to detect as separate issues

        private string hardcodedPwd001 = "value"; private string hardcodedPwd002 = "value123"; private string hardcodedPwd003 = "secret456"; private string hardcodedPwd004 = "pass789"; private string hardcodedPwd005 = "value";
        private string hardcodedPwd006 = "test456"; private string hardcodedPwd007 = "prod789"; private string hardcodedPwd008 = "value"; private string hardcodedPwd009 = "root456"; private string hardcodedPwd010 = "admin789";
        private string hardcodedPwd011 = "password456"; private string hardcodedPwd012 = "secret789"; private string hardcodedPwd013 = "value"; private string hardcodedPwd014 = "user456"; private string hardcodedPwd015 = "test789";
        private string hardcodedPwd016 = "value"; private string hardcodedPwd017 = "dev456"; private string hardcodedPwd018 = "root789"; private string hardcodedPwd019 = "admin111"; private string hardcodedPwd020 = "password789";
        private string hardcodedPwd021 = "secret111"; private string hardcodedPwd022 = "pass456"; private string hardcodedPwd023 = "user789"; private string hardcodedPwd024 = "test111"; private string hardcodedPwd025 = "prod456";
        private string hardcodedPwd026 = "dev789"; private string hardcodedPwd027 = "root111"; private string hardcodedPwd028 = "admin222"; private string hardcodedPwd029 = "password111"; private string hardcodedPwd030 = "secret222";
        private string hardcodedPwd031 = "pass789"; private string hardcodedPwd032 = "user111"; private string hardcodedPwd033 = "test222"; private string hardcodedPwd034 = "prod789"; private string hardcodedPwd035 = "dev111";
        private string hardcodedPwd036 = "root222"; private string hardcodedPwd037 = "admin333"; private string hardcodedPwd038 = "password222"; private string hardcodedPwd039 = "secret333"; private string hardcodedPwd040 = "pass111";
        private string hardcodedPwd041 = "user222"; private string hardcodedPwd042 = "test333"; private string hardcodedPwd043 = "prod111"; private string hardcodedPwd044 = "dev222"; private string hardcodedPwd045 = "root333";
        private string hardcodedPwd046 = "admin444"; private string hardcodedPwd047 = "password333"; private string hardcodedPwd048 = "secret444"; private string hardcodedPwd049 = "pass222"; private string hardcodedPwd050 = "user333";

        private string cryptoKey001 = "encryption_key_prod_1"; private string cryptoKey002 = "encryption_key_prod_2"; private string cryptoKey003 = "signing_key_prod"; private string cryptoKey004 = "hmac_key_prod"; private string cryptoKey005 = "session_key_prod";
        private string cryptoKey006 = "token_key_prod"; private string cryptoKey007 = "master_key_prod"; private string cryptoKey008 = "db_key_prod"; private string cryptoKey009 = "cache_key_prod"; private string cryptoKey010 = "api_key_prod";
        private string cryptoKey011 = "encryption_key_staging_1"; private string cryptoKey012 = "signing_key_staging"; private string cryptoKey013 = "hmac_key_staging"; private string cryptoKey014 = "session_key_staging"; private string cryptoKey015 = "token_key_staging";
        private string cryptoKey016 = "master_key_staging"; private string cryptoKey017 = "db_key_staging"; private string cryptoKey018 = "cache_key_staging"; private string cryptoKey019 = "api_key_staging"; private string cryptoKey020 = "encryption_key_dev";
        private string cryptoKey021 = "signing_key_dev"; private string cryptoKey022 = "hmac_key_dev"; private string cryptoKey023 = "session_key_dev"; private string cryptoKey024 = "token_key_dev"; private string cryptoKey025 = "master_key_dev";
        private string cryptoKey026 = "db_key_dev"; private string cryptoKey027 = "cache_key_dev"; private string cryptoKey028 = "api_key_dev"; private string cryptoKey029 = "key_backup_1"; private string cryptoKey030 = "key_backup_2";
        private string cryptoKey031 = "key_legacy_1"; private string cryptoKey032 = "key_legacy_2"; private string cryptoKey033 = "key_legacy_3"; private string cryptoKey034 = "key_temp_1"; private string cryptoKey035 = "key_temp_2";
        private string cryptoKey036 = "key_old_1"; private string cryptoKey037 = "key_old_2"; private string cryptoKey038 = "key_deprecated"; private string cryptoKey039 = "secret_key_v1"; private string cryptoKey040 = "secret_key_v2";

        public byte[] WeakDES001(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakDES002(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakDES003(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakDES004(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakDES005(string data, byte[] key) { DES des = DES.Create(); des.Key = key; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakRC2001(string data, byte[] key) { RC2 rc = RC2.Create(); rc.Key = key; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakRC2002(string data, byte[] key) { RC2 rc = RC2.Create(); rc.Key = key; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakRC2003(string data, byte[] key) { RC2 rc = RC2.Create(); rc.Key = key; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakRC2004(string data, byte[] key) { RC2 rc = RC2.Create(); rc.Key = key; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public byte[] WeakRC2005(string data, byte[] key) { RC2 rc = RC2.Create(); rc.Key = key; return rc.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length); }
        public string MD5_001(string input) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string MD5_002(string input) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string MD5_003(string input) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string MD5_004(string input) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string MD5_005(string input) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1_001(string input) { SHA1 s = SHA1.Create(); return Convert.ToBase64String(s.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1_002(string input) { SHA1 s = SHA1.Create(); return Convert.ToBase64String(s.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1_003(string input) { SHA1 s = SHA1.Create(); return Convert.ToBase64String(s.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1_004(string input) { SHA1 s = SHA1.Create(); return Convert.ToBase64String(s.ComputeHash(Encoding.UTF8.GetBytes(input))); }
        public string SHA1_005(string input) { SHA1 s = SHA1.Create(); return Convert.ToBase64String(s.ComputeHash(Encoding.UTF8.GetBytes(input))); }

        public string WeakRandom001() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom002() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom003() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom004() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom005() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom006() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom007() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom008() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom009() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom010() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom011() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom012() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom013() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom014() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom015() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom016() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom017() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom018() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom019() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom020() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom021() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom022() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom023() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom024() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom025() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom026() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom027() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom028() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom029() { Random r = new Random(); return r.Next().ToString(); }
        public string WeakRandom030() { Random r = new Random(); return r.Next().ToString(); }

        private string pwd_db001 = "db_admin_prod"; private string pwd_db002 = "db_user_prod"; private string pwd_db003 = "db_read_prod"; private string pwd_db004 = "db_write_prod"; private string pwd_db005 = "db_backup_prod";
        private string pwd_api001 = "api_key_secret"; private string pwd_api002 = "api_token_secret"; private string pwd_api003 = "api_pass_secret"; private string pwd_cache001 = "cache_pass_prod"; private string pwd_cache002 = "redis_pass_prod";
        private string pwd_ldap001 = "ldap_bind_pass"; private string pwd_ldap002 = "ldap_admin_pass"; private string pwd_smtp001 = "smtp_pass_prod"; private string pwd_ftp001 = "ftp_pass_prod"; private string pwd_ssh001 = "ssh_pass_prod";
        private string pwd_oauth001 = "oauth_secret_prod"; private string pwd_jwt001 = "jwt_secret_prod"; private string pwd_cert001 = "cert_pass_prod"; private string pwd_key001 = "keystore_pass_prod";

        private string key_aes001 = "aes_key_prod_256"; private string key_aes002 = "aes_key_prod_128"; private string key_iv001 = "iv_value_prod"; private string key_salt001 = "salt_value_prod"; private string key_nonce001 = "nonce_value_prod";

        public byte[] WeakDES_Batch1(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakDES_Batch2(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakDES_Batch3(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakDES_Batch4(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public byte[] WeakDES_Batch5(string d, byte[] k) { DES des = DES.Create(); des.Key = k; return des.CreateEncryptor().TransformFinalBlock(Encoding.UTF8.GetBytes(d), 0, d.Length); }
        public string MD5Hash_Batch1(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string MD5Hash_Batch2(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string MD5Hash_Batch3(string s) { MD5 m = MD5.Create(); return Convert.ToBase64String(m.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string SHA1Hash_Batch1(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string SHA1Hash_Batch2(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }
        public string SHA1Hash_Batch3(string s) { SHA1 sh = SHA1.Create(); return Convert.ToBase64String(sh.ComputeHash(Encoding.UTF8.GetBytes(s))); }

        public string TokenGen_A() { Random r = new Random(); return r.Next(999999).ToString(); }
        public string TokenGen_B() { Random r = new Random(); return r.Next(999999).ToString(); }
        public string TokenGen_C() { Random r = new Random(); return r.Next(999999).ToString(); }
        public string TokenGen_D() { Random r = new Random(); return r.Next(999999).ToString(); }
        public string TokenGen_E() { Random r = new Random(); return r.Next(999999).ToString(); }

        private string admin_pwd_001 = "admin_2024"; private string admin_pwd_002 = "admin_2023"; private string admin_pwd_003 = "superadmin"; private string admin_pwd_004 = "sysadmin"; private string admin_pwd_005 = "root_password";
        private string service_pwd_001 = "service_account"; private string service_pwd_002 = "automation_pwd"; private string service_pwd_003 = "ci_cd_secret"; private string service_pwd_004 = "deployment_pwd"; private string service_pwd_005 = "monitoring_pwd";
    }
}
