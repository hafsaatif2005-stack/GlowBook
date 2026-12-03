
using glowbook;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class WishlistManagerTests
    {
        private WishlistManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new WishlistManager();
        }

        [TestMethod]
        public void AddItem_ValidItem_ReturnsTrue()
        {
            WishlistItem item = new WishlistItem
            {
                WishlistId = 1,
                ProductName = "Vitamin C Serum",
                Brand = "Garnier",
                Category = "Serum"
            };

            bool result = manager.AddItem(item);

            Assert.IsTrue(result);
            Assert.AreEqual(1, manager.Items.Count);
        }

        [TestMethod]
        public void AddItem_DuplicateItem_ReturnsFalse()
        {
            WishlistItem item1 = new WishlistItem
            {
                WishlistId = 1,
                ProductName = "CeraVe Cleanser"
            };

            WishlistItem item2 = new WishlistItem
            {
                WishlistId = 2,
                ProductName = "CeraVe Cleanser"
            };

            manager.AddItem(item1);

            bool result = manager.AddItem(item2);

            Assert.IsFalse(result);
            Assert.AreEqual(1, manager.Items.Count);
        }

        [TestMethod]
        public void MarkAsPurchased_ExistingItem_ReturnsTrue()
        {
            WishlistItem item = new WishlistItem
            {
                WishlistId = 1,
                ProductName = "Moisturiser"
            };

            manager.AddItem(item);

            bool result = manager.MarkAsPurchased(1);

            Assert.IsTrue(result);
            Assert.IsTrue(item.IsPurchased);
        }

        [TestMethod]
        public void RemoveItem_ExistingItem_ReturnsTrue()
        {
            WishlistItem item = new WishlistItem
            {
                WishlistId = 1,
                ProductName = "Sunscreen"
            };

            manager.AddItem(item);

            bool result = manager.RemoveItem(1);

            Assert.IsTrue(result);
            Assert.AreEqual(0, manager.Items.Count);
        }
    }
}
