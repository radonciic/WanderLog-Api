using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Domain
{
    public interface IAccountRepository
    {
        Task<Account> GetAccountByIdAsync(Guid id);
        Task<List<Account>> GetAccountsByIdsAsync(List<Guid> ids);
        Task<Account> GetAccountByEmailAsync(string email);
       Task<Account> Login(string email,string password);
       Task<List<Account>> GetAllAccountsAsync();
       Task CreateAccountAsync(Account account);
       Task UpdateAccountAsync(Account account);
       Task DeleteAccountAsync(Guid id);
        
    }
}
