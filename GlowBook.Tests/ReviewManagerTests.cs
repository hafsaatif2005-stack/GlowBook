
using glowbook;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class ReviewManagerTests
    {
        private ReviewManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new ReviewManager();
        }

        [TestMethod]
        public void AddReview_ValidReview_ReturnsTrue()
        {
            ProductReview review = new ProductReview
            {
                ReviewId = 1,
                ProductName = "CeraVe Cleanser",
                Rating = 5,
                Review = "Very good cleanser."
            };

            bool result = manager.AddReview(review);

            Assert.IsTrue(result);
            Assert.AreEqual(1, manager.Reviews.Count);
        }

        [TestMethod]
        public void AddReview_InvalidRating_ReturnsFalse()
        {
            ProductReview review = new ProductReview
            {
                ProductName = "CeraVe Cleanser",
                Rating = 6,
                Review = "Good product."
            };

            bool result = manager.AddReview(review);

            Assert.IsFalse(result);
        }
    }
}
