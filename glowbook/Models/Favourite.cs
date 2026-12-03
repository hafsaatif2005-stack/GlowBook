
namespace glowbook.Models
{
    public class Favourite
    {
        public int FavouriteId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public string Brand { get; set; } = "";

        public string Category { get; set; } = "";
    }
}
