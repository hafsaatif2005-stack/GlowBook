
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
    }
}
