

namespace E_Commerce.Domain.Contracts;

public interface ICasheRepository
{
    Task<string?> GetAsync(string CasheKey);
    Task SetAsync(string CasheKey, string Cashevalue,TimeSpan? TTL =default);
}
