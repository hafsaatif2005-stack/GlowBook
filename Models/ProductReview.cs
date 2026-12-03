
using System;

namespace glowbook.Models
{
    public class ProductReview
    {
        public int ReviewId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public int Rating { get; set; }

        public string Review { get; set; } = "";

        public DateTime ReviewDate { get; set; }

        public bool IsValidRating()
        {
            return Rating >= 1 && Rating <= 5;
        }
    }
}
