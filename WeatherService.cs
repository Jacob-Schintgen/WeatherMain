using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace WeatherWinForms
{
    public class WeatherData
    {
        public string LocationName { get; set; }
        public string Country { get; set; }
        public string LocalTime { get; set; }
        public int Temperature { get; set; }
        public string WeatherDescription { get; set; }
        public int FeelsLike { get; set; }
        public int UvIndex { get; set; }
        public string Query { get; set; }
    }

    public static class WeatherService
    {
        private static readonly HttpClient client = new HttpClient();
        private const string Url = "http://api.weatherstack.com/current";

        public static async Task<WeatherData> GetWeatherAsync(string city, string apiKey)
        {
            var uri = $"{Url}?access_key={Uri.EscapeDataString(apiKey)}&query={Uri.EscapeDataString(city)}&units=f";
            var resp = await client.GetAsync(uri);
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception($"API Error: {resp.StatusCode}");
            }
            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // check for success - weatherstack returns "error" key on failure
            if (root.TryGetProperty("success", out var succ) && succ.ValueKind == JsonValueKind.False)
            {
                // sometimes there's an "error" object
                if (root.TryGetProperty("error", out var err))
                {
                    throw new Exception(err.ToString());
                }
                throw new Exception("API returned success=false");
            }

            var data = new WeatherData();
            // Safe extraction with checks
            if (root.TryGetProperty("location", out var loc))
            {
                data.LocationName = loc.GetProperty("name").GetString();
                data.Country = loc.GetProperty("country").GetString();
                data.LocalTime = loc.GetProperty("localtime").GetString();
            }
            if (root.TryGetProperty("current", out var curr))
            {
                data.Temperature = curr.GetProperty("temperature").GetInt32();
                data.FeelsLike = curr.GetProperty("feelslike").GetInt32();
                data.UvIndex = curr.GetProperty("uv_index").GetInt32();
                if (curr.TryGetProperty("weather_descriptions", out var arr) && arr.GetArrayLength() > 0)
                {
                    data.WeatherDescription = arr[0].GetString();
                }
            }
            if (root.TryGetProperty("request", out var req))
            {
                data.Query = req.GetProperty("query").GetString();
            }
            return data;
        }
    }
}
