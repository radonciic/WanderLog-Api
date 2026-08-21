using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application
{
    public interface IGeocodingService
    {
        Task<GeoCoordinates?> GetCoordinatesAsync(string placeName);
        Task<string?> GetPlaceNameAsync(double latitude, double longitude);
    }
}
