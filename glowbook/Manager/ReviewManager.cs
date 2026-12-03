
using System.Collections.Generic;
using System.Linq;
using glowbook.Models;

namespace glowbook
{
    public class ReviewManager
    {
        private readonly List<ProductReview> reviews =
            new List<ProductReview>();

        public IReadOnlyList<ProductReview> Reviews
        {
            get { return reviews.AsReadOnly(); }
        }

        public bool AddReview(ProductReview review)
        {
            if (review == null ||
                string.IsNullOrWhiteSpace(review.ProductName) ||
                string.IsNullOrWhiteSpace(review.Review) ||
                !review.IsValidRating())
                return false;

            reviews.Add(review);
            return true;
        }

        public bool RemoveReview(int reviewId)
        {
            ProductReview review = reviews.FirstOrDefault(
                r => r.ReviewId == reviewId);

            if (review == null)
                return false;

            reviews.Remove(review);
            return true;
        }

        public List<ProductReview> GetReviewsForProduct(
            string productName)
        {
            return reviews
                .Where(r => r.ProductName.Equals(
                    productName,
                    System.StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public double GetAverageRating(string productName)
        {
            List<ProductReview> productReviews =
                GetReviewsForProduct(productName);

            if (productReviews.Count == 0)
                return 0;

            return productReviews.Average(r => r.Rating);
        }
    }
}
