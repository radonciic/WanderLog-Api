using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface IExpensesRepository
    {
        Task<Expenses> GetExpenseByIdAsync(Guid id);        
        Task<List<Expenses>> GetExpensesByTripIdAsync(Guid tripId);
        Task<List<Expenses>> GetExpensesByAccountId(Guid accountId);
        Task<List<Expenses>> GetExpensesByDailyEntryIdAsync(Guid dailyEntryId);
        Task<List<Expenses>> GetExpensesByDestinationIdAsync(Guid destinationId);
        Task CreateExpenseAsync(Expenses expense);
        Task UpdateExpenseAsync(Expenses expense);
        Task DeleteExpenseAsync(Guid id);
    }
}
