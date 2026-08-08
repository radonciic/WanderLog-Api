using WonderLog.Domain;
using WonderLog.Persistance;

namespace WonderLog.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly WonderLogDbContext _context;

        public IAccountRepository Accounts { get; }
        public ITripRepository Trips { get; }
        public IDestinationRepository Destinations { get; }
        public IItineraryItemsRepository ItineraryItems { get; }
        public IDailyEntryRepository DailyEntries { get; }
        public IExpensesRepository Expenses { get; }
        public ILikeRepository Likes { get; }
        public ICommentRepository Comments { get; }
        public IReportRepository Reports { get; }
        public IExchangeRateCacheRepository ExchangeRateCache { get; }


        public UnitOfWork(
            WonderLogDbContext context,
            IAccountRepository accountRepository,
            ITripRepository tripRepository,
            IDestinationRepository destinationRepository,
            IItineraryItemsRepository itineraryItemsRepository,
            IDailyEntryRepository dailyEntryRepository,
            IExpensesRepository expensesRepository,
            ILikeRepository likeRepository,
            ICommentRepository commentRepository,
            IReportRepository reportRepository,
            IExchangeRateCacheRepository exchangeRateCacheRepository) 
        {
            _context = context;
            Accounts = accountRepository;
            Trips = tripRepository;
            Destinations = destinationRepository; ;
            ItineraryItems = itineraryItemsRepository;
            DailyEntries = dailyEntryRepository;
            Expenses = expensesRepository;  
            Likes = likeRepository;
            Comments = commentRepository;   
            Reports = reportRepository;
            ExchangeRateCache = exchangeRateCacheRepository;
        }

        public async Task CommitAsync()
        {
            await Task.CompletedTask;
        }
    }
}