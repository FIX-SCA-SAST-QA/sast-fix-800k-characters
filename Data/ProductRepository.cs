using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using ECommerceApp.Models;

namespace ECommerceApp.Data
{
    public interface IProductRepository
    {
        Product GetProduct(int id);
        List<Product> GetAllProducts();
        void SaveProduct(Product product);
        void DeleteProduct(int id);
    }

    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Product GetProduct(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE Id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapProduct(reader);
                        }
                    }
                }
            }
            return null;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE IsActive = 1", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(MapProduct(reader));
                        }
                    }
                }
            }
            return products;
        }

        public void SaveProduct(Product product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = product.Id == 0
                    ? "INSERT INTO Products (Name, Description, Price, StockQuantity, Category, CreatedDate, IsActive) VALUES (@name, @desc, @price, @stock, @cat, @date, @active)"
                    : "UPDATE Products SET Name = @name, Description = @desc, Price = @price, StockQuantity = @stock, Category = @cat, IsActive = @active WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", product.Name);
                    cmd.Parameters.AddWithValue("@desc", product.Description);
                    cmd.Parameters.AddWithValue("@price", product.Price);
                    cmd.Parameters.AddWithValue("@stock", product.StockQuantity);
                    cmd.Parameters.AddWithValue("@cat", product.Category);
                    cmd.Parameters.AddWithValue("@date", product.CreatedDate);
                    cmd.Parameters.AddWithValue("@active", product.IsActive ? 1 : 0);
                    if (product.Id != 0)
                        cmd.Parameters.AddWithValue("@id", product.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE Id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private Product MapProduct(SqlDataReader reader)
        {
            return new Product
            {
                Id = (int)reader["Id"],
                Name = reader["Name"].ToString(),
                Description = reader["Description"].ToString(),
                Price = (decimal)reader["Price"],
                StockQuantity = (int)reader["StockQuantity"],
                Category = reader["Category"].ToString(),
                CreatedDate = (DateTime)reader["CreatedDate"],
                IsActive = (bool)reader["IsActive"]
            };
        }

        public List<Product> GetProductsByCategory(string category)
        {
            List<Product> products = new List<Product>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE Category = '" + category + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        products.Add(MapProduct(reader));
                }
            }
            return products;
        }

        public void LogProductAccess(string productId)
        {
            File.AppendAllText("/logs/products.log", "Accessed: " + productId + "\n");
        }

        // CWE-89: SQL Injection - more instances
        public List<Product> GetProductByName(string name)
        {
            List<Product> products = new List<Product>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE Name = '" + name + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        products.Add(MapProduct(reader));
                }
            }
            return products;
        }

        public List<Product> GetProductByDescription(string desc)
        {
            List<Product> products = new List<Product>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE Description LIKE '" + desc + "%'";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        products.Add(MapProduct(reader));
                }
            }
            return products;
        }

        public List<Product> FilterProducts(string filterCriteria)
        {
            List<Product> products = new List<Product>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE " + filterCriteria;
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        products.Add(MapProduct(reader));
                }
            }
            return products;
        }

        // CWE-117: Log Injection
        public void LogProductAction(string action, string productId)
        {
            File.AppendAllText("/logs/actions.log", "Action: " + action + " | Product: " + productId + "\n");
        }

        public void LogProductUpdate(string update)
        {
            File.AppendAllText("/logs/updates.log", "Update: " + update + "\n");
        }

        public void LogProductDeletion(string productId, string reason)
        {
            File.AppendAllText("/logs/deletions.log", "Deleted: " + productId + " | Reason: " + reason + "\n");
        }

        // CWE-73: Path Traversal
        public byte[] ReadProductFile(string filename)
        {
            string basePath = "/data/products/";
            string fullPath = basePath + filename;
            return File.ReadAllBytes(fullPath);
        }

        public string ReadProductConfig(string configName)
        {
            string path = "/config/" + configName;
            return File.ReadAllText(path);
        }

        // CWE-259: Hardcoded Credentials
        private string _adminPassword = "product_admin_password";
        private string _dbPassword = "product_db_password";
        private string _apiKey = "product_api_key_secret";
        private string _encryptionKey = "product_encryption_key";
    }
}
