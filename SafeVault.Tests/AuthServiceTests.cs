using SafeVault.Models;
using SafeVault.Repositories;
using SafeVault.Services;
using Xunit;

namespace SafeVault.Tests;

public class AuthServiceTests
{
    [Fact]
    public void HashPassword_ReturnsBcryptHashInsteadOfOriginalPassword()
    {
        var service = CreateAuthService();
        const string password = "CorrectPassword123!";

        var passwordHash = service.HashPassword(password);

        Assert.NotEqual(password, passwordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify(password, passwordHash));
    }

    [Fact]
    public void VerifyPassword_ReturnsTrueForCorrectPassword()
    {
        var service = CreateAuthService();
        const string password = "CorrectPassword123!";
        var passwordHash = service.HashPassword(password);

        var result = service.VerifyPassword(password, passwordHash);

        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_ReturnsFalseForIncorrectPassword()
    {
        var service = CreateAuthService();
        var passwordHash = service.HashPassword("CorrectPassword123!");

        var result = service.VerifyPassword(
            "IncorrectPassword123!",
            passwordHash);

        Assert.False(result);
    }

    [Fact]
    public async Task AuthenticateUserAsync_ReturnsNullWhenUsernameDoesNotExist()
    {
        var repository = new FakeUserRepository();
        var service = new AuthService(repository);

        var result = await service.AuthenticateUserAsync(
            "missing_user",
            "CorrectPassword123!");

        Assert.Null(result);
    }

    [Fact]
    public async Task AuthenticateUserAsync_ReturnsNullWhenPasswordIsIncorrect()
    {
        const string correctPassword = "CorrectPassword123!";
        var user = CreateUser(correctPassword);
        var repository = new FakeUserRepository(user);
        var service = new AuthService(repository);

        var result = await service.AuthenticateUserAsync(
            user.Username,
            "IncorrectPassword123!");

        Assert.Null(result);
    }

    [Fact]
    public async Task AuthenticateUserAsync_ReturnsUserWhenCredentialsAreCorrect()
    {
        const string password = "CorrectPassword123!";
        var user = CreateUser(password);
        var repository = new FakeUserRepository(user);
        var service = new AuthService(repository);

        var result = await service.AuthenticateUserAsync(
            user.Username,
            password);

        Assert.Same(user, result);
    }

    private static AuthService CreateAuthService()
    {
        return new AuthService(new FakeUserRepository());
    }

    private static User CreateUser(string password)
    {
        return new User
        {
            Id = 1,
            Username = "test_user",
            Email = "test@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = "User"
        };
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        private User? _user;

        public FakeUserRepository(User? user = null)
        {
            _user = user;
        }

        public Task<User?> GetUserByUsernameAsync(
            string username,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = _user is not null &&
                       string.Equals(
                           _user.Username,
                           username,
                           StringComparison.Ordinal)
                ? _user
                : null;

            return Task.FromResult(user);
        }

        public Task CreateUserAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            _user = user;
            return Task.CompletedTask;
        }
    }
}