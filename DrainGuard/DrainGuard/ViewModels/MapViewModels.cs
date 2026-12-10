using DrainGuard.Models;

namespace DrainGuard.ViewModels
{
    public class MapExplorerViewModel
    {
        public List<Area> Areas { get; set; } = new();
        public List<Drain> Drains { get; set; } = new();
        public int? SelectedAreaId { get; set; }
        public ReportSeverity? SelectedSeverity { get; set; }
        public ReportStatus? SelectedStatus { get; set; }
        public string GoogleMapsApiKey { get; set; } = string.Empty;
        public bool HasGoogleMapsKey => !string.IsNullOrWhiteSpace(GoogleMapsApiKey);
        public double CenterLat { get; set; }
        public double CenterLng { get; set; }
        public int Zoom { get; set; }
    }

    public class MapMarkerDto
    {
        public int ReportId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string AreaName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double PriorityScore { get; set; }
        public string PriorityCategory { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsVerified { get; set; }
        public bool IsSampleData { get; set; }
        public string DetailsUrl { get; set; } = string.Empty;
    }
}
