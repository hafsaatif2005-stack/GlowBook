
namespace glowbook.Models
{
    public class WishlistItem
    {
        public int WishlistId { get; set; }

        public string ProductName { get; set; } = "";

        public string Brand { get; set; } = "";

        public string Category { get; set; } = "";

        public decimal EstimatedPrice { get; set; }

        public string PurchaseStatus { get; set; } = "Not Purchased";

        public bool IsPurchased
        {
            get { return PurchaseStatus == "Purchased"; }
            set
            {
                PurchaseStatus = value
                    ? "Purchased"
                    : "Not Purchased";
            }
        }
    }
}
