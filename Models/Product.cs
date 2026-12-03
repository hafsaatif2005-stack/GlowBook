
using System;
using System.Collections.Generic;

namespace glowbook.Models
{
    public enum ProductExpiryStatus
    {
        Active,
        ExpiringSoon,
        Expired
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public string SkinType { get; set; } = "";
        public DateTime PurchaseDate { get; set; }
        public DateTime OpeningDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Description { get; set; } = "";

        public List<string> Validate()
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(ProductName))
                errors.Add("Product name is required.");

            if (Price < 0)
                errors.Add("Price cannot be negative.");

            if (ExpiryDate.Date < PurchaseDate.Date)
                errors.Add("Expiry date cannot be before purchase date.");

            if (OpeningDate.Date < PurchaseDate.Date)
                errors.Add("Opening date cannot be before purchase date.");

            return errors;
        }

        public ProductExpiryStatus GetExpiryStatus(
            int reminderDays = 30)
        {
            if (ExpiryDate.Date < DateTime.Today)
                return ProductExpiryStatus.Expired;

            int daysRemaining =
                (ExpiryDate.Date - DateTime.Today).Days;

            if (daysRemaining <= reminderDays)
                return ProductExpiryStatus.ExpiringSoon;

            return ProductExpiryStatus.Active;
        }

        public int GetDaysUntilExpiry()
        {
            return (ExpiryDate.Date - DateTime.Today).Days;
        }
    }
}
