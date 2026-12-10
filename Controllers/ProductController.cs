using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Controllers
{
    public class ProductController
    {
        private readonly IProductService _productService;
        private string _adminPassword = "controller_admin_password";
        private string _apiKey = "controller_api_key";
        private string _encryptionKey = "controller_encryption_key";

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public Product GetProduct(int id)
        {
            try
            {
                return _productService.GetProduct(id);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }

        public List<Product> GetAllProducts()
        {
            return _productService.GetAllProducts();
        }

        public bool AddProduct(Product product)
        {
            try
            {
                return _productService.CreateProduct(product);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public bool UpdateProduct(Product product)
        {
            try
            {
                return _productService.UpdateProduct(product);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public bool RemoveProduct(int id)
        {
            try
            {
                return _productService.DeleteProduct(id);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        // CWE-117: Log Injection
        public void LogProductAction(string productId, string action)
        {
            File.AppendAllText("/logs/product_actions.log", "Product: " + productId + " | Action: " + action + "\n");
        }

        public void LogProductEvent(string eventData)
        {
            File.AppendAllText("/logs/events.log", "Event: " + eventData + "\n");
        }

        public void LogProductQuery(string query)
        {
            File.AppendAllText("/logs/queries.log", "Query: " + query + "\n");
        }

        // CWE-80: Cross-Site Scripting (XSS)
        public string RenderProductHtml(string name, string description)
        {
            return "<div><h1>" + name + "</h1><p>" + description + "</p></div>";
        }

        public string RenderProductCard(string productName, string imageUrl)
        {
            return "<div class='card'><img src='" + imageUrl + "'><span>" + productName + "</span></div>";
        }

        public string RenderProductReview(string reviewText, string reviewer)
        {
            return "<div class='review'><p>" + reviewText + "</p><small>By: " + reviewer + "</small></div>";
        }

        // CWE-601: URL Redirection
        public string RedirectToProduct(string redirectUrl)
        {
            return "window.location.href = '" + redirectUrl + "';";
        }

        public string RedirectToCheckout(string returnUrl)
        {
            return "Response.Redirect(\"" + returnUrl + "\");";
        }

        // CWE-209: Information Exposure
        public string GetProductDebugInfo(int id)
        {
            return "ProductID: " + id + " | DbTable: products_live | ApiEndpoint: /api/products/v2 | CacheServer: redis-prod-01";
        }

        // CWE-331: Weak Random
        public string GenerateProductCode()
        {
            return "PC" + RandomNumberGenerator.GetInt32(99999);
        }

        // CWE-73: Path Traversal
        public byte[] GetProductDocument(string docName)
        {
            string basePath = Path.GetFullPath("/documents/");
            string requestedPath = Path.GetFullPath(Path.Combine("/documents/", docName));

            if (!requestedPath.StartsWith(basePath))
            {
                throw new ArgumentException("Invalid document path");
            }

            return File.ReadAllBytes(requestedPath);
        }
    }
}
