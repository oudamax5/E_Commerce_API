
using E_Commerce.Domain.Contracts;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repositories
{
    public class CasheRepository : ICasheRepository
    {
        private readonly IDatabase _database;
        public CasheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string CasheKey)
        {
            var Value = await _database.StringGetAsync(CasheKey);
            return Value.IsNullOrEmpty ? null : Value.ToString();
        }

        public async Task SetAsync(string CasheKey, string Cashevalue, TimeSpan? TTL = null)
        {
            await _database.StringSetAsync(CasheKey, Cashevalue, TTL ?? TimeSpan.FromDays(2));
        }
    }
}
