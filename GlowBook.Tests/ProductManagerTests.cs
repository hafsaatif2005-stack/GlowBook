
using System;
using glowbook.Manager;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class ProductManagerTests
    {
        private ProductManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new ProductManager();
        }

        [TestMethod]
        public void AddProduct_ValidProduct_ReturnsTrue()
        {
            Product product = new Product
            {
                ProductId = 1,
                ProductName = "CeraVe Cleanser",
                Brand = "CeraVe",
                Category = "Cleanser",
                Price = 45,
                PurchaseDate = DateTime.Today,
                OpeningDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddMonths(6)
            };

            bool result = manager.AddProduct(product);

            Assert.IsTrue(result);
            Assert.AreEqual(1, manager.Products.Count);
        }

        [TestMethod]
        public void AddProduct_EmptyName_ReturnsFalse()
        {
            Product product = new Product
            {
                ProductName = "",
                Price = 45,
                PurchaseDate = DateTime.Today,
                OpeningDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddMonths(6)
            };

            bool result = manager.AddProduct(product);

            Assert.IsFalse(result);
            Assert.AreEqual(0, manager.Products.Count);
        }

        [TestMethod]
        public void SearchProducts_ExistingProduct_ReturnsProduct()
        {
            Product product = new Product
            {
                ProductId = 1,
                ProductName = "CeraVe Cleanser",
                Brand = "CeraVe",
                Category = "Cleanser",
                Price = 45,
                PurchaseDate = DateTime.Today,
                OpeningDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddMonths(6)
            };

            manager.AddProduct(product);

            var results = manager.SearchProducts("CeraVe");

            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("CeraVe Cleanser",
                results[0].ProductName);
        }

        [TestMethod]
        public void RemoveProduct_ExistingProduct_ReturnsTrue()
        {
            Product product = new Product
            {
                ProductId = 1,
                ProductName = "CeraVe Cleanser",
                Price = 45,
                PurchaseDate = DateTime.Today,
                OpeningDate = DateTime.Today,
                ExpiryDate = DateTime.Today.AddMonths(6)
            };

            manager.AddProduct(product);

            bool result = manager.RemoveProduct(1);

            Assert.IsTrue(result);
            Assert.AreEqual(0, manager.Products.Count);
        }
    }
}
