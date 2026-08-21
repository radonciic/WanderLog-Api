using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;

namespace WonderLog.Application.Services
{

    public interface IPhotoProcessingService
    {
        Task<DailyEntryPhoto> ProcessAndSaveAsync(Stream fileStream, string fileName);
    }

}
