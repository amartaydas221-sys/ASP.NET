using RigCraft.Data.Entities;

namespace RigCraft.Models
{
    public class PcBuilderViewModel
    {
        public Product? Cpu { get; set; }
        public Product? Motherboard { get; set; }
        public Product? Ram { get; set; }
        public Product? Gpu { get; set; }
        public Product? Psu { get; set; }
        public Product? Case { get; set; }

        public int EstimatedWattage { get; set; }
        public decimal TotalPrice { get; set; }

        public List<string> CompatibilityWarnings { get; set; } = new();
        public bool IsCompatible => CompatibilityWarnings.Count == 0;
    }
}