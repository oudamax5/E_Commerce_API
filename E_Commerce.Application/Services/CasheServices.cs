

using E_Commerce.Application.Contract;
using E_Commerce.Domain.Contracts;
using System.Text.Json;

namespace E_Commerce.Application.Services
{
    public class CasheServices : ICasheServices
    {
        private readonly ICasheRepository _casheRepository;

        public CasheServices(ICasheRepository casheRepository)
        {
            _casheRepository = casheRepository;
        }

        public async Task<string?> GetDataAsync(string CasheKey)
       => await _casheRepository.GetAsync(CasheKey);

        public async Task SetDataAsync(string CasheKey, object Cashevalue, TimeSpan? TTL = null)
        {
           var JsonValue = JsonSerializer.Serialize(Cashevalue, new JsonSerializerOptions{
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            });
            await _casheRepository.SetAsync(CasheKey, JsonValue, TTL);
        }
    }
}
