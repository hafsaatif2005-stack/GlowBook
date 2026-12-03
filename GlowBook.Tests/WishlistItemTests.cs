
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class WishlistItemTests
    {
        [TestMethod]
        public void WishlistItem_DefaultStatusIsNotPurchased()
        {
            WishlistItem item = new WishlistItem();

            Assert.AreEqual("Not Purchased", item.PurchaseStatus);
            Assert.IsFalse(item.IsPurchased);
        }

        [TestMethod]
        public void WishlistItem_IsPurchasedUpdatesPurchaseStatus()
        {
            WishlistItem item = new WishlistItem
            {
                ProductName = "Hydrating Serum",
                Brand = "The Ordinary",
                IsPurchased = true
            };

            Assert.IsTrue(item.IsPurchased);
            Assert.AreEqual("Purchased", item.PurchaseStatus);
        }

        [TestMethod]
        public void WishlistItem_CanStoreProductDetails()
        {
            WishlistItem item = new WishlistItem
            {
                ProductName = "Cleanser",
                Brand = "CeraVe",
                Category = "Cleanser",
                EstimatedPrice = 45
            };

            Assert.AreEqual("Cleanser", item.ProductName);
            Assert.AreEqual("CeraVe", item.Brand);
            Assert.AreEqual(45, item.EstimatedPrice);
        }
    }
}
