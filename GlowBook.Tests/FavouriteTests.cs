
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class FavouriteTests
    {
        [TestMethod]
        public void Favourite_CanStoreProductDetails()
        {
            Favourite favourite = new Favourite
            {
                FavouriteId = 1,
                ProductId = 10,
                ProductName = "Hydrating Cleanser",
                Brand = "CeraVe",
                Category = "Cleanser"
            };

            Assert.AreEqual(1, favourite.FavouriteId);
            Assert.AreEqual(10, favourite.ProductId);
            Assert.AreEqual("Hydrating Cleanser", favourite.ProductName);
            Assert.AreEqual("CeraVe", favourite.Brand);
            Assert.AreEqual("Cleanser", favourite.Category);
        }

        [TestMethod]
        public void Favourite_DefaultValuesAreValid()
        {
            Favourite favourite = new Favourite();

            Assert.AreEqual(0, favourite.FavouriteId);
            Assert.AreEqual("", favourite.ProductName);
            Assert.AreEqual("", favourite.Brand);
        }
    }
}
