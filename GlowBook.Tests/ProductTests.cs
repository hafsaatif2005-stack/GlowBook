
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
    }
}
