using System.Collections.Generic;
using BookStore.Data.Entities;

namespace BookStore.Models
{
    public class AdminDashboardModel
    {
        public int TotalBooks { get; set; }
        public int TotalOrders { get; set; }
        public int TotalResaleListings { get; set; }
        public int TotalStudents { get; set; }
        public decimal TotalRevenue { get; set; }

        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<Book> RecentBooks { get; set; } = new List<Book>();
    }
}