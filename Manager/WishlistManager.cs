
using System.Collections.Generic;
using System.Linq;
using glowbook.Models;

namespace glowbook
{
    public class WishlistManager
    {
        private readonly List<WishlistItem> items =
            new List<WishlistItem>();

        public IReadOnlyList<WishlistItem> Items
        {
            get { return items.AsReadOnly(); }
        }

        public bool AddItem(WishlistItem item)
        {
            if (item == null ||
                string.IsNullOrWhiteSpace(item.ProductName))
                return false;

            bool alreadyExists = items.Any(i =>
                i.ProductName.Equals(
                    item.ProductName,
                    System.StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
                return false;

            items.Add(item);
            return true;
        }

        public bool RemoveItem(int wishlistId)
        {
            WishlistItem item = items.FirstOrDefault(
                i => i.WishlistId == wishlistId);

            if (item == null)
                return false;

            items.Remove(item);
            return true;
        }

        public bool MarkAsPurchased(int wishlistId)
        {
            WishlistItem item = items.FirstOrDefault(
                i => i.WishlistId == wishlistId);

            if (item == null)
                return false;

            item.IsPurchased = true;
            return true;
        }

        public List<WishlistItem> GetUnpurchasedItems()
        {
            return items
                .Where(i => !i.IsPurchased)
                .ToList();
        }
    }
}
