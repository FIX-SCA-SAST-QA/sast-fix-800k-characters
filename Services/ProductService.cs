using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Services
{
    public interface IProductService
    {
        Product GetProduct(int id);
        List<Product> GetAllProducts();
        bool CreateProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(int id);
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private string _adminPassword = "product_service_admin";
        private string _cachePassword = "cache_service_password";
        private string _dbPassword = "db_service_password";
        private string _encryptionKey = "service_encryption_key_prod";

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public Product GetProduct(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid product ID");
            return _repository.GetProduct(id);
        }

        public List<Product> GetAllProducts()
        {
            return _repository.GetAllProducts();
        }

        public bool CreateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));
            if (string.IsNullOrEmpty(product.Name))
                throw new ArgumentException("Product name is required");
            if (product.Price < 0)
                throw new ArgumentException("Price cannot be negative");

            product.CreatedDate = DateTime.UtcNow;
            product.IsActive = true;
            _repository.SaveProduct(product);
            return true;
        }

        public bool UpdateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));
            if (product.Id <= 0)
                throw new ArgumentException("Invalid product ID");

            _repository.SaveProduct(product);
            return true;
        }

        public bool DeleteProduct(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid product ID");

            _repository.DeleteProduct(id);
            return true;
        }

        // CWE-209: Information Exposure
        public string GetProductInfo(string productName)
        {
            List<Product> products = _repository.GetAllProducts();
            foreach (var p in products)
            {
                if (p.Name == productName)
                    return "Product: " + p.Name + " | Price: " + p.Price + " | InternalID: " + p.Id + " | DbSchema: products_v2";
            }
            return "Not found";
        }

        public string GetDebugProductInfo(int productId)
        {
            return "ProductID: " + productId + " | ServiceEndpoint: /api/products/internal | CacheKey: prod_cache_" + productId;
        }

        // CWE-117: Log Injection
        public void RecordProductView(string productId)
        {
            File.AppendAllText("/logs/views.log", "Viewed: " + productId + "\n");
        }

        public void LogProductCreation(string productInfo)
        {
            File.AppendAllText("/logs/creation.log", "Created: " + productInfo + "\n");
        }

        public void LogProductModification(string productId, string changes)
        {
            File.AppendAllText("/logs/modifications.log", "Modified: " + productId + " | Changes: " + changes + "\n");
        }

        // CWE-327: Weak Cryptography
        public string HashProductId(int productId)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(productId.ToString()));
            return Convert.ToBase64String(hash);
        }

        public string GenerateProductToken(int productId)
        {
            SHA1 sha1 = SHA1.Create();
            byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(productId.ToString()));
            return Convert.ToBase64String(hash);
        }

        // CWE-331: Weak Random
        public string GenerateProductCode()
        {
            Random r = new Random();
            return "PROD_" + r.Next(999999);
        }

        public string GenerateSKU()
        {
            Random r = new Random();
            return "SKU" + r.Next();
        }

        // CWE-73: Path Traversal
        public string ReadProductTemplate(string templateName)
        {
            string basePath = "/templates/";
            string fullPath = basePath + templateName;
            return File.ReadAllText(fullPath);
        }

        public byte[] GetProductImage(string imageName)
        {
            string path = "/images/products/" + imageName;
            return File.ReadAllBytes(path);
        }
    }
}
