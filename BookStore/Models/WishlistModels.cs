using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class WishlistViewModel
    {
        public List<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
        public List<PriceAlert> ActivePriceAlerts { get; set; } = new List<PriceAlert>();
    }
}