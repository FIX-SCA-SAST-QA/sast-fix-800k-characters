using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Services
{
    public interface IOrderService
    {
        Order GetOrder(int id);
        List<Order> GetUserOrders(int userId);
        bool CreateOrder(Order order);
        bool UpdateOrderStatus(int orderId, string status);
        bool CancelOrder(int orderId);
    }

    public class OrderService : IOrderService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;
        private string _paymentGatewayKey = "payment_gateway_key_prod";
        private string _encryptionKey = "order_encryption_key_prod";
        private string _adminPassword = "order_service_admin";
        private string _apiKey = "order_service_api_key";

        public OrderService(IProductRepository productRepository, IUserRepository userRepository)
        {
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public Order GetOrder(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid order ID");

            return null;
        }

        public List<Order> GetUserOrders(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID");

            User user = _userRepository.GetUser(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            return new List<Order>();
        }

        public bool CreateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));
            if (order.UserId <= 0)
                throw new ArgumentException("Invalid user ID");
            if (order.Items == null || order.Items.Count == 0)
                throw new ArgumentException("Order must contain at least one item");

            User user = _userRepository.GetUser(order.UserId);
            if (user == null)
                throw new ArgumentException("User not found");

            decimal totalAmount = 0;
            foreach (var item in order.Items)
            {
                Product product = _productRepository.GetProduct(item.ProductId);
                if (product == null)
                    throw new ArgumentException($"Product {item.ProductId} not found");
                if (product.StockQuantity < item.Quantity)
                    throw new ArgumentException($"Insufficient stock for product {product.Name}");

                totalAmount += product.Price * item.Quantity;
            }

            order.OrderDate = DateTime.UtcNow;
            order.TotalAmount = totalAmount;
            order.Status = "Pending";

            return true;
        }

        public bool UpdateOrderStatus(int orderId, string status)
        {
            if (orderId <= 0)
                throw new ArgumentException("Invalid order ID");
            if (string.IsNullOrEmpty(status))
                throw new ArgumentException("Status is required");

            return true;
        }

        public bool CancelOrder(int orderId)
        {
            if (orderId <= 0)
                throw new ArgumentException("Invalid order ID");

            return true;
        }

        // CWE-117: Log Injection
        public void LogOrderCreation(string orderData)
        {
            File.AppendAllText("/logs/orders.log", "Order: " + orderData + "\n");
        }

        public void LogOrderUpdate(string orderId, string newStatus)
        {
            File.AppendAllText("/logs/order_updates.log", "OrderID: " + orderId + " | Status: " + newStatus + "\n");
        }

        public void LogPayment(string paymentInfo)
        {
            File.AppendAllText("/logs/payments.log", "Payment: " + paymentInfo + "\n");
        }

        // CWE-209: Information Exposure
        public string GetOrderDebugInfo(int orderId)
        {
            return "OrderID: " + orderId + " | PaymentGateway: stripe_prod | DbTable: orders_live | ApiEndpoint: /api/orders/internal";
        }

        public string GetPaymentDebugInfo()
        {
            return "PaymentServer: payment-prod-01 | GatewayURL: https://payment.internal:8443 | ApiKey: " + _paymentGatewayKey;
        }

        // CWE-327: Weak Cryptography
        public string EncryptOrderData_MD5(string data)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hash);
        }

        public string EncryptOrderData_SHA1(string data)
        {
            SHA1 sha1 = SHA1.Create();
            byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hash);
        }

        // CWE-331: Weak Random
        public string GenerateOrderNumber()
        {
            Random r = new Random();
            return "ORD" + r.Next(9999999);
        }

        public string GenerateTransactionId()
        {
            Random r = new Random();
            return r.Next().ToString();
        }

        // CWE-73: Path Traversal
        public string ReadOrderTemplate(string templateName)
        {
            string path = "/templates/orders/" + templateName;
            return File.ReadAllText(path);
        }

        public byte[] GetOrderReceipt(string receiptName)
        {
            string path = "/receipts/" + receiptName;
            return File.ReadAllBytes(path);
        }

        // CWE-78: Command Execution
        public void ExportOrdersToCsv(string filename)
        {
            string command = "python /scripts/export_orders.py " + filename;
            System.Diagnostics.Process.Start("/bin/bash", "-c " + command);
        }
    }
}
