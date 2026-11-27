using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class OrderHistoryViewModel
    {
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}