using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Domain;
using WonderLog.Infrastructure.Settings;

namespace WonderLog.Infrastructure
{
    public class AccountRepository : RepositoryBase<Account>, IAccountRepository
    {

        public AccountRepository(IOptions<MongoDbSettings> settings) : base(settings)
        {
        }

        public async Task<Account> GetAccountByIdAsync(Guid id)
        {
            return await _collection.Find(Builders<Account>.Filter.Eq("_id", id.ToString())).FirstOrDefaultAsync();
        }

        public async Task<Account> GetAccountByEmailAsync(string email)
        {
            return await _collection.Find(Builders<Account>.Filter.Eq("Email", email)).FirstOrDefaultAsync();
        }
        public async Task<Account> Login(string email,string password)
        {
            var filter = Builders<Account>.Filter.And(
                    Builders<Account>.Filter.Eq("Email", email),
                    Builders<Account>.Filter.Eq("PasswordHash", password)
                );
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }
        public async Task<List<Account>> GetAllAccountsAsync()
        {
            return await _collection.Find(Builders<Account>.Filter.Empty).ToListAsync();
        }

        public async Task CreateAccountAsync(Account account)
        {
            await CreateAsync(account);
        }

        public async Task UpdateAccountAsync(Account account)
        {
            await UpdateAsync(account.Id.ToString(), account);
        }

        public async Task DeleteAccountAsync(Guid id)
        {
            await DeleteAsync(id.ToString());
        }

       
        public async Task<List<Account>> GetAccountsByIdsAsync(List<Guid> ids)
        {
            var idsAsString = ids.Select(id => id.ToString()).ToList();
            var filter = Builders<Account>.Filter.In("_id", idsAsString);
            return await _collection.Find(filter).ToListAsync();
        }
    
    }
}
