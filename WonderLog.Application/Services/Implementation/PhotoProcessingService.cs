using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using WonderLog.Domain;
using System.IO;
using Microsoft.Extensions.Hosting;

namespace WonderLog.Application.Services
{
    public class PhotoProcessingService(
     IGeocodingService geocodingService,
      IHostEnvironment env) : IPhotoProcessingService
    {
        public async Task<DailyEntryPhoto> ProcessAndSaveAsync(Stream fileStream, string fileName)
        {
            var (latitude, longitude) = ExtractGpsCoordinates(fileStream);

            var uploadsFolder = Path.Combine(env.ContentRootPath, "uploads", "photos");
            System.IO.Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            fileStream.Position = 0;
            await using (var outputStream = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(outputStream);
            }

            string? locationName = null;
            if (latitude.HasValue && longitude.HasValue)
            {
                locationName = await geocodingService.GetPlaceNameAsync(latitude.Value, longitude.Value);
            }

            return new DailyEntryPhoto
            {
                Url = $"/api/v1/dailyentry/photos/{uniqueFileName}",
                Latitude = latitude,
                Longitude = longitude,
                LocationName = locationName,
                UploadedAt = DateTime.UtcNow
            };
        }

        private static (double? Latitude, double? Longitude) ExtractGpsCoordinates(Stream fileStream)
        {
            try
            {
                fileStream.Position = 0;
                var directories = ImageMetadataReader.ReadMetadata(fileStream);
                var gpsDirectory = directories.OfType<GpsDirectory>().FirstOrDefault();
                var location = gpsDirectory?.GetGeoLocation();
                if (location is null || location.Value.IsZero)
                    return (null, null);
                return (location.Value.Latitude, location.Value.Longitude);
            }
            catch
            {
                return (null, null);
            }
        }
    }
}
