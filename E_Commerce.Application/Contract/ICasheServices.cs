
namespace E_Commerce.Application.Contract;

public interface ICasheServices
{
    Task<string?> GetDataAsync(string CasheKey);
    Task SetDataAsync(string CasheKey, object Cashevalue, TimeSpan? TTL = default);
}
