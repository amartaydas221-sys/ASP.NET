namespace RigCraft.Data.Entities
{
    public class Category
    {    
        
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
