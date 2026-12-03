
using System;
using System.Collections.Generic;
using System.Linq;
using glowbook.Models;

namespace glowbook
{
    public class ExpiryManager
    {
        public List<Product> GetExpiredProducts(
            List<Product> products)
        {
            return GetProductsByStatus(
                products, ProductExpiryStatus.Expired);
        }

        public List<Product> GetExpiringSoonProducts(
            List<Product> products, int reminderDays = 30)
        {
            return GetProductsByStatus(
                products,
                ProductExpiryStatus.ExpiringSoon,
                reminderDays);
        }

        public List<Product> GetActiveProducts(
            List<Product> products)
        {
            return GetProductsByStatus(
                products, ProductExpiryStatus.Active);
        }

        private List<Product> GetProductsByStatus(
            List<Product> products,
            ProductExpiryStatus status,
            int reminderDays = 30)
        {
            ArgumentNullException.ThrowIfNull(products);

            return products
                .Where(p => p.GetExpiryStatus(reminderDays) == status)
                .OrderBy(p => p.ExpiryDate)
                .ToList();
        }

        public int GetDaysRemaining(Product product)
        {
            if (product == null)
                return 0;

            return product.GetDaysUntilExpiry();
        }
    }
}
