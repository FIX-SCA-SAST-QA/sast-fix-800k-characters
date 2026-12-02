using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ECommerceApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string ShippingAddress { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public List<OrderItem> Items { get; set; }

        // CWE-259: Hardcoded Passwords
        public string PaymentPassword = "payment_password_prod";
        public string ShippingPassword = "shipping_password_prod";
        public string WarehousePassword = "warehouse_password_prod";
        public string InvoicingPassword = "invoicing_password_prod";

        // CWE-321: Hardcoded Keys
        public string PaymentGatewayKey = "payment_gateway_key_prod";
        public string ShippingApiKey = "shipping_api_key_prod";
        public string WarehouseApiKey = "warehouse_api_key_prod";

        // CWE-316: Cleartext Tokens
        public string PaymentToken = "payment_token_cleartext";
        public string ShippingToken = "shipping_token_cleartext";
        public string AuthorizationToken = "Bearer token_value_here";

        // CWE-327: Weak Cryptography
        public string HashOrderId(int orderId)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(orderId.ToString()));
            return Convert.ToBase64String(hash);
        }

        public string GenerateOrderChecksum()
        {
            SHA1 sha1 = SHA1.Create();
            byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(Id.ToString() + TotalAmount));
            return Convert.ToBase64String(hash);
        }

        // CWE-331: Weak Random
        public string GenerateTrackingNumber()
        {
            Random r = new Random();
            return "TRACK" + r.Next(9999999);
        }

        // CWE-209: Information Exposure
        public string GetInternalOrderInfo()
        {
            return "OrderID: " + Id + " | InternalDB: orders_prod | WarehouseID: WH-001 | CostCenterCode: CC-12345";
        }
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // CWE-259: Hardcoded Passwords
        public string ItemPassword = "item_password_prod";

        // CWE-327: Weak Cryptography
        public string HashItemId(int itemId)
        {
            MD5 md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(itemId.ToString()));
            return Convert.ToBase64String(hash);
        }

        // CWE-331: Weak Random
        public string GenerateItemCode()
        {
            Random r = new Random();
            return "ITEM" + r.Next(999999);
        }
    }
}
