using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface IExchangeRateCacheRepository
    {
        Task<decimal> GetOrFetchRateAsync(string fromCurrency, string toCurrency, DateTime date);
    }
}
