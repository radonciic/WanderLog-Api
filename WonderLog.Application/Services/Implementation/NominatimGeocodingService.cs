using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public class NominatimGeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;

        public NominatimGeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<GeoCoordinates?> GetCoordinatesAsync(string placeName)
        {
            if (string.IsNullOrWhiteSpace(placeName))
                return null;

            var requestUrl = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(placeName)}&format=json&limit=1";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Add("User-Agent", "WonderLog-App");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            var results = await response.Content.ReadFromJsonAsync<List<NominatimResult>>();

            var firstResult = results?.FirstOrDefault();
            if (firstResult is null)
                return null;

            if (!double.TryParse(firstResult.Lat, System.Globalization.CultureInfo.InvariantCulture, out var latitude) ||
                !double.TryParse(firstResult.Lon, System.Globalization.CultureInfo.InvariantCulture, out var longitude))
                return null;

            return new GeoCoordinates
            {
                Latitude = latitude,
                Longitude = longitude
            };
        }


        public async Task<string?> GetPlaceNameAsync(double latitude, double longitude)
        {
            var lat = latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var lon = longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var requestUrl = $"https://nominatim.openstreetmap.org/reverse?lat={lat}&lon={lon}&format=json";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Add("User-Agent", "WonderLog-App");

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<NominatimReverseResult>();
            return result?.DisplayName;
        }

        private class NominatimReverseResult
        {
            [JsonPropertyName("display_name")]
            public string? DisplayName { get; set; }
        }

        private class NominatimResult
        {
            [JsonPropertyName("lat")]
            public string? Lat { get; set; }

            [JsonPropertyName("lon")]
            public string? Lon { get; set; }
        }
    }
}