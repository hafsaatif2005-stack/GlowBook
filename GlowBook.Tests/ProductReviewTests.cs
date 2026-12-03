
using System;
using glowbook.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GlowBook.Tests
{
    [TestClass]
    public class ProductReviewTests
    {
        [TestMethod]
        public void IsValidRating_ValidRating_ReturnsTrue()
        {
            ProductReview review = new ProductReview
            {
                ProductName = "CeraVe Cleanser",
                Rating = 5,
                Review = "Very good product.",
                ReviewDate = DateTime.Today
            };

            Assert.IsTrue(review.IsValidRating());
        }

        [TestMethod]
        public void IsValidRating_RatingBelowOne_ReturnsFalse()
        {
            ProductReview review = new ProductReview
            {
                Rating = 0
            };

            Assert.IsFalse(review.IsValidRating());
        }

        [TestMethod]
        public void IsValidRating_RatingAboveFive_ReturnsFalse()
        {
            ProductReview review = new ProductReview
            {
                Rating = 6
            };

            Assert.IsFalse(review.IsValidRating());
        }
    }
}
