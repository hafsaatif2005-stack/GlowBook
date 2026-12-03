
using glowbook;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class FavouriteManagerTests
    {
        private FavouriteManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new FavouriteManager();
        }

        [TestMethod]
        public void AddFavourite_ValidFavourite_ReturnsTrue()
        {
            Favourite favourite = new Favourite
            {
                FavouriteId = 1,
                ProductName = "CeraVe Cleanser",
                Brand = "CeraVe",
                Category = "Cleanser"
            };

            bool result = manager.AddFavourite(favourite);

            Assert.IsTrue(result);
            Assert.AreEqual(1, manager.Favourites.Count);
        }

        [TestMethod]
        public void AddFavourite_DuplicateFavourite_ReturnsFalse()
        {
            manager.AddFavourite(new Favourite
            {
                FavouriteId = 1,
                ProductName = "CeraVe Cleanser"
            });

            bool result = manager.AddFavourite(new Favourite
            {
                FavouriteId = 2,
                ProductName = "CeraVe Cleanser"
            });

            Assert.IsFalse(result);
            Assert.AreEqual(1, manager.Favourites.Count);
        }

        [TestMethod]
        public void IsFavourite_ExistingProduct_ReturnsTrue()
        {
            manager.AddFavourite(new Favourite
            {
                FavouriteId = 1,
                ProductName = "CeraVe Cleanser"
            });

            Assert.IsTrue(
                manager.IsFavourite("CeraVe Cleanser"));
        }

        [TestMethod]
        public void RemoveFavourite_ExistingFavourite_ReturnsTrue()
        {
            manager.AddFavourite(new Favourite
            {
                FavouriteId = 1,
                ProductName = "CeraVe Cleanser"
            });

            bool result = manager.RemoveFavourite(1);

            Assert.IsTrue(result);
            Assert.AreEqual(0, manager.Favourites.Count);
        }
    }
}
