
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

        [TestMethod]
        public void GetAverageRating_ReturnsCorrectAverage()
        {
            manager.AddReview(new ProductReview
            {
                ProductName = "CeraVe Cleanser",
                Rating = 4,
                Review = "Good."
            });

            manager.AddReview(new ProductReview
            {
                ProductName = "CeraVe Cleanser",
                Rating = 2,
                Review = "Average."
            });

            double average =
                manager.GetAverageRating("CeraVe Cleanser");

            Assert.AreEqual(3.0, average);
        }

        [TestMethod]
        public void RemoveReview_ExistingReview_ReturnsTrue()
        {
            manager.AddReview(new ProductReview
            {
                ReviewId = 1,
                ProductName = "CeraVe Cleanser",
                Rating = 5,
                Review = "Excellent."
            });

            bool result = manager.RemoveReview(1);

            Assert.IsTrue(result);
            Assert.AreEqual(0, manager.Reviews.Count);
        }
    }
}
