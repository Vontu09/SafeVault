using SafeVault.Models;

namespace SafeVault.Repositories;

public interface IUserRepository
{
    Task<User?> GetUserByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);

    Task CreateUserAsync(
    User user,
    CancellationToken cancellationToken = default);
}