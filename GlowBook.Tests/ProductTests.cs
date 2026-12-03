
using System;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class ProductTests
    {
        [TestMethod]
        public void Validate_ValidProduct_ReturnsNoErrors()
        {
            Product product = new Product
            {
                ProductName = "Hydrating Cleanser",
                Price = 50,
                PurchaseDate = DateTime.Today,
                OpeningDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddMonths(6)
            };

            var errors = product.Validate();

            Assert.AreEqual(0, errors.Count);
        }

        [TestMethod]
        public void Validate_EmptyProductName_ReturnsError()
        {
            Product product = new Product
            {
                ProductName = "",
                Price = 50,
                PurchaseDate = DateTime.Today,
                OpeningDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddMonths(6)
            };

            var errors = product.Validate();

            Assert.IsTrue(errors.Count > 0);
        }

        [TestMethod]
        public void Validate_NegativePrice_ReturnsError()
        {
            Product product = new Product
            {
                ProductName = "Cleanser",
                Price = -10,
                PurchaseDate = DateTime.Today,
                OpeningDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddMonths(6)
            };

            var errors = product.Validate();

            Assert.IsTrue(errors.Count > 0);
        }

        [TestMethod]
        public void GetExpiryStatus_ExpiredProduct_ReturnsExpired()
        {
            Product product = new Product
            {
                ExpiryDate = DateTime.Today.AddDays(-1)
            };

            Assert.AreEqual(
                ProductExpiryStatus.Expired,
                product.GetExpiryStatus());
        }

        [TestMethod]
        public void GetExpiryStatus_ProductExpiringSoon_ReturnsExpiringSoon()
        {
            Product product = new Product
            {
                ExpiryDate = DateTime.Today.AddDays(10)
            };

            Assert.AreEqual(
                ProductExpiryStatus.ExpiringSoon,
                product.GetExpiryStatus());
        }

        [TestMethod]
        public void GetExpiryStatus_ActiveProduct_ReturnsActive()
        {
            Product product = new Product
            {
                ExpiryDate = DateTime.Today.AddDays(60)
            };

            Assert.AreEqual(
                ProductExpiryStatus.Active,
                product.GetExpiryStatus());
        }
    }
}
