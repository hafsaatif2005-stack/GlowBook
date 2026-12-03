
using System;
using System.Collections.Generic;
using System.Linq;
using glowbook.Models;

namespace glowbook.Manager
{
    public class ProductManager
    {
        private readonly List<Product> products = new List<Product>();

        public IReadOnlyList<Product> Products
        {
            get { return products.AsReadOnly(); }
        }

        public bool AddProduct(Product product)
        {
            if (product == null || product.Validate().Count > 0)
                return false;

            products.Add(product);
            return true;
        }

        public bool RemoveProduct(int productId)
        {
            Product product = products.FirstOrDefault(
                p => p.ProductId == productId);

            if (product == null)
                return false;

            products.Remove(product);
            return true;
        }

        public Product SearchProduct(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return null;

            return products.FirstOrDefault(
                p => string.Equals(
                    p.ProductName,
                    productName,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Product> SearchProducts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Product>(products);

            return products
                .Where(p =>
                    ContainsKeyword(p.ProductName, keyword) ||
                    ContainsKeyword(p.Brand, keyword) ||
                    ContainsKeyword(p.Category, keyword))
                .ToList();
        }

        private bool ContainsKeyword(string value, string keyword)
        {
            return !string.IsNullOrEmpty(value) &&
                   value.Contains(
                       keyword,
                       StringComparison.OrdinalIgnoreCase);
        }

        public List<Product> GetExpiredProducts()
        {
            return products
                .Where(p => p.GetExpiryStatus() ==
                    ProductExpiryStatus.Expired)
                .ToList();
        }

        public List<Product> GetExpiringSoonProducts(
            int reminderDays = 30)
        {
            return products
                .Where(p => p.GetExpiryStatus(reminderDays) ==
                    ProductExpiryStatus.ExpiringSoon)
                .ToList();
        }
    }
}
