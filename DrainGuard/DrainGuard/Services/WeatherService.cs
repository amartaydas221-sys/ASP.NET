using System.Text.Json;
using DrainGuard.Data;
using DrainGuard.Models;
using Microsoft.EntityFrameworkCore;

namespace DrainGuard.Services
{
    public interface IWeatherService
    {
        Task<WeatherObservation?> GetLatestObservationAsync(int? areaId = null);
        Task<WeatherObservation> SyncLiveDhakaWeatherAsync();
        Task<WeatherObservation> RecordManualRainfallAsync(int? areaId, double rainfallMmPerHour, double forecastNext3HoursMm, string condition, string source = "Manual Field Gauge");
    }

    public class WeatherService : IWeatherService
    {
        private readonly DrainGuardDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<WeatherService> _logger;

        public WeatherService(
            DrainGuardDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<WeatherService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<WeatherObservation?> GetLatestObservationAsync(int? areaId = null)
        {
            if (areaId.HasValue)
            {
                var areaObs = await _context.WeatherObservations
                    .Where(w => w.AreaId == areaId.Value)
                    .OrderByDescending(w => w.ObservedAt)
                    .FirstOrDefaultAsync();
                if (areaObs != null) return areaObs;
            }

            return await _context.WeatherObservations
                .OrderByDescending(w => w.ObservedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<WeatherObservation> SyncLiveDhakaWeatherAsync()
        {
            const string url = "https://api.open-meteo.com/v1/forecast?latitude=23.8103&longitude=90.4125&current=temperature_2m,relative_humidity_2m,rain,precipitation,wind_speed_10m,weather_code&hourly=rain&forecast_days=1";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(5);

                using var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                await using var stream = await response.Content.ReadAsStreamAsync();
                using var doc = await JsonDocument.ParseAsync(stream);

                var current = doc.RootElement.GetProperty("current");
                double rain = current.TryGetProperty("rain", out var rEl) ? rEl.GetDouble() : 0;
                double precip = current.TryGetProperty("precipitation", out var pEl) ? pEl.GetDouble() : rain;
                double temp = current.TryGetProperty("temperature_2m", out var tEl) ? tEl.GetDouble() : 30.0;
                double humidity = current.TryGetProperty("relative_humidity_2m", out var hEl) ? hEl.GetDouble() : 80.0;
                double wind = current.TryGetProperty("wind_speed_10m", out var wEl) ? wEl.GetDouble() : 10.0;
                int code = current.TryGetProperty("weather_code", out var cEl) ? cEl.GetInt32() : 0;

                double forecast3h = 0;
                if (doc.RootElement.TryGetProperty("hourly", out var hourly) &&
                    hourly.TryGetProperty("rain", out var rainArr) &&
                    rainArr.ValueKind == JsonValueKind.Array)
                {
                    int currentHour = Math.Clamp(DateTime.UtcNow.AddHours(6).Hour, 0, Math.Max(0, rainArr.GetArrayLength() - 1));
                    for (int i = currentHour; i < Math.Min(currentHour + 3, rainArr.GetArrayLength()); i++)
                    {
                        forecast3h += rainArr[i].GetDouble();
                    }
                }

                double rainRate = Math.Max(rain, precip);
                var obs = new WeatherObservation
                {
                    AreaId = null,
                    Source = "Open-Meteo Live Dhaka",
                    RainfallMmPerHour = Math.Round(rainRate, 1),
                    ForecastNext3HoursMm = Math.Round(forecast3h, 1),
                    TemperatureCelsius = Math.Round(temp, 1),
                    HumidityPercent = Math.Round(humidity, 1),
                    WindSpeedKmh = Math.Round(wind, 1),
                    WeatherCondition = DescribeWeatherCode(code, rainRate),
                    IsHeavyRainAlert = rainRate >= 15 || forecast3h >= 30,
                    ObservedAt = DateTime.UtcNow,
                    IsSampleData = false
                };

                _context.WeatherObservations.Add(obs);
                await _context.SaveChangesAsync();
                return obs;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not reach Open-Meteo live weather API; returning fallback observation.");
                var fallback = new WeatherObservation
                {
                    AreaId = null,
                    Source = "Offline Fallback (Open-Meteo unreachable)",
                    RainfallMmPerHour = 12.5,
                    ForecastNext3HoursMm = 28.0,
                    TemperatureCelsius = 29.4,
                    HumidityPercent = 86.0,
                    WindSpeedKmh = 14.0,
                    WeatherCondition = "Moderate Monsoon Rain (Fallback)",
                    IsHeavyRainAlert = false,
                    ObservedAt = DateTime.UtcNow,
                    IsSampleData = true
                };
                _context.WeatherObservations.Add(fallback);
                await _context.SaveChangesAsync();
                return fallback;
            }
        }

        public async Task<WeatherObservation> RecordManualRainfallAsync(
            int? areaId,
            double rainfallMmPerHour,
            double forecastNext3HoursMm,
            string condition,
            string source = "Manual Field Gauge")
        {
            var obs = new WeatherObservation
            {
                AreaId = areaId,
                Source = source,
                RainfallMmPerHour = Math.Clamp(rainfallMmPerHour, 0, 250),
                ForecastNext3HoursMm = Math.Clamp(forecastNext3HoursMm, 0, 400),
                TemperatureCelsius = 28.5,
                HumidityPercent = rainfallMmPerHour > 10 ? 92 : 76,
                WindSpeedKmh = rainfallMmPerHour > 20 ? 24 : 11,
                WeatherCondition = string.IsNullOrWhiteSpace(condition) ? "Observed Rainfall" : condition.Trim(),
                IsHeavyRainAlert = rainfallMmPerHour >= 15 || forecastNext3HoursMm >= 30,
                ObservedAt = DateTime.UtcNow,
                IsSampleData = false
            };

            _context.WeatherObservations.Add(obs);
            await _context.SaveChangesAsync();
            return obs;
        }

        private static string DescribeWeatherCode(int code, double rain)
        {
            if (rain >= 25) return "Heavy Monsoon Downpour";
            if (rain >= 7.5) return "Moderate Rain";
            if (rain > 0.2) return "Light Rain / Drizzle";
            return code switch
            {
                0 => "Clear Sky",
                1 or 2 or 3 => "Partly Cloudy / Overcast",
                45 or 48 => "Fog / Mist",
                >= 95 => "Thunderstorm",
                _ => "Humid Dhaka Sky"
            };
        }
    }
}
