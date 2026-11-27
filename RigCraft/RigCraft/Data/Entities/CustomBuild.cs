// Store public unique share code so friends can inspect each other's PC builds
public class CustomBuild
{
    public int BuildId { get; set; }
    public string ShareCode { get; set; } = Guid.NewGuid().ToString("N")[..8]; // e.g. "a3f89b1c"
    public string BuildName { get; set; } = "My Gaming Rig";
    public int? CpuId { get; set; }
    public int? MotherboardId { get; set; }
    public int? RamId { get; set; }
    public int? GpuId { get; set; }
    public int? PsuId { get; set; }
    public int? CaseId { get; set; }
    public int EstimatedWattage { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}