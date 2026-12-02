

namespace E_Commerce.Application.Contract;

public interface ITokenServices
{
    string CreateToken(string userId, string userName, string email, IReadOnlyList<string> Role);
}
