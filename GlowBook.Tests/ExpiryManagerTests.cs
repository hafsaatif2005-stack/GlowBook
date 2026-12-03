
using System;
using System.Collections.Generic;
using glowbook;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class ExpiryManagerTests
    {
        private ExpiryManager manager;
        private List<Product> products;

        [TestInitialize]
        public void Setup()
        {
            manager = new ExpiryManager();

            products = new List<Product>
            {
                new Product
                {
                    ProductId = 1,
                    ProductName = "Expired Cleanser",
                    ExpiryDate = DateTime.Today.AddDays(-5)
                },
                new Product
                {
                    ProductId = 2,
                    ProductName = "Expiring Serum",
                    ExpiryDate = DateTime.Today.AddDays(10)
                },
                new Product
                {
                    ProductId = 3,
                    ProductName = "Active Moisturiser",
                    ExpiryDate = DateTime.Today.AddDays(60)
                }
            };
        }

        [TestMethod]
        public void GetExpiredProducts_ReturnsExpiredProducts()
        {
            var result = manager.GetExpiredProducts(products);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Expired Cleanser", result[0].ProductName);
        }

        [TestMethod]
        public void GetExpiringSoonProducts_ReturnsProductsWithin30Days()
        {
            var result = manager.GetExpiringSoonProducts(products);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Expiring Serum", result[0].ProductName);
        }

        [TestMethod]
        public void GetActiveProducts_ReturnsProductsNotExpiringSoon()
        {
            var result = manager.GetActiveProducts(products);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Active Moisturiser", result[0].ProductName);
        }

        [TestMethod]
        public void GetDaysRemaining_ReturnsCorrectNumberOfDays()
        {
            int result = manager.GetDaysRemaining(products[1]);

            Assert.AreEqual(10, result);
        }
    }
}
