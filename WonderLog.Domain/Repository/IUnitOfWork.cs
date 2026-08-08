using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;


namespace WonderLog.Domain
{
    public interface IUnitOfWork
    {
        IAccountRepository Accounts { get; }
        ITripRepository Trips { get; }
        IDestinationRepository Destinations { get; }
        IItineraryItemsRepository ItineraryItems { get; }
        IDailyEntryRepository DailyEntries { get; }
        IExpensesRepository Expenses { get; }   
        ILikeRepository Likes { get; }
        ICommentRepository Comments { get; }
        IReportRepository Reports { get; }
        IExchangeRateCacheRepository ExchangeRateCache { get; }


        Task CommitAsync();
    }
}
