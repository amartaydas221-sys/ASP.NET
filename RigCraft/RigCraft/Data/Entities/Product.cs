namespace RigCraft.Data.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }

        // Specs used for compatibility calculation
        public string? SocketType { get; set; }   
        public string? RamType { get; set; }      
        public string? FormFactor { get; set; }   
        public int? WattageDraw { get; set; }     
        public int? PsuWattage { get; set; }      

        public Category Category { get; set; } = null!;
    }
}