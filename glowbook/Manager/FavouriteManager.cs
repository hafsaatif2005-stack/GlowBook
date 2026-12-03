
using System.Collections.Generic;
using System.Linq;
using glowbook.Models;

namespace glowbook
{
    public class FavouriteManager
    {
        private readonly List<Favourite> favourites =
            new List<Favourite>();

        public IReadOnlyList<Favourite> Favourites
        {
            get { return favourites.AsReadOnly(); }
        }

        public bool AddFavourite(Favourite favourite)
        {
            if (favourite == null ||
                string.IsNullOrWhiteSpace(favourite.ProductName))
                return false;

            bool alreadyExists = favourites.Any(f =>
                f.ProductName.Equals(
                    favourite.ProductName,
                    System.StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
                return false;

            favourites.Add(favourite);
            return true;
        }

        public bool RemoveFavourite(int favouriteId)
        {
            Favourite favourite = favourites.FirstOrDefault(
                f => f.FavouriteId == favouriteId);

            if (favourite == null)
                return false;

            favourites.Remove(favourite);
            return true;
        }

        public bool IsFavourite(string productName)
        {
            return favourites.Any(f =>
                f.ProductName.Equals(
                    productName,
                    System.StringComparison.OrdinalIgnoreCase));
        }
    }
}
