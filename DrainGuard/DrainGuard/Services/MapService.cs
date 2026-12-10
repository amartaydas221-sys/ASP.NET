namespace DrainGuard.Services
{
    public interface IMapService
    {
        string GetGoogleMapsApiKey();
        bool HasGoogleMapsKey();
        double DefaultCenterLat { get; }
        double DefaultCenterLng { get; }
        int DefaultZoom { get; }
        bool IsWithinDhakaBounds(double lat, double lng);
        double CalculateDistanceMeters(double lat1, double lng1, double lat2, double lng2);
        string BuildGoogleMapsDirectionsUrl(double lat, double lng);
    }

    public class MapService : IMapService
    {
        private readonly IConfiguration _configuration;

        public MapService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetGoogleMapsApiKey() =>
            _configuration["GoogleMaps:ApiKey"]?.Trim() ?? string.Empty;

        public bool HasGoogleMapsKey() =>
            !string.IsNullOrWhiteSpace(GetGoogleMapsApiKey());

        public double DefaultCenterLat =>
            _configuration.GetValue<double?>("GoogleMaps:DefaultCenterLat") ?? 23.8103;

        public double DefaultCenterLng =>
            _configuration.GetValue<double?>("GoogleMaps:DefaultCenterLng") ?? 90.4125;

        public int DefaultZoom =>
            _configuration.GetValue<int?>("GoogleMaps:DefaultZoom") ?? 12;

        public bool IsWithinDhakaBounds(double lat, double lng)
        {
            return lat is >= 23.60 and <= 23.98 && lng is >= 90.28 and <= 90.56;
        }

        public double CalculateDistanceMeters(double lat1, double lng1, double lat2, double lng2)
        {
            const double earthRadiusMeters = 6371000;
            double dLat = DegreesToRadians(lat2 - lat1);
            double dLng = DegreesToRadians(lng2 - lng1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                       Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return earthRadiusMeters * c;
        }

        public string BuildGoogleMapsDirectionsUrl(double lat, double lng)
        {
            return $"https://www.google.com/maps/dir/?api=1&destination={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lng.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
        }

        private static double DegreesToRadians(double deg) => deg * (Math.PI / 180.0);
    }
}
