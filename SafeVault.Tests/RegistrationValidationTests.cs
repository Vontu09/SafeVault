using System.ComponentModel.DataAnnotations;
using SafeVault.Pages;
using Xunit;

namespace SafeVault.Tests;

public class RegistrationValidationTests
{
    [Fact]
    public void UsernameShorterThanThreeCharacters_ShouldBeInvalid()
    {
        var model = CreateValidModel();
        model.Username = "ab";

        Assert.False(IsValid(model));
    }

    [Fact]
    public void UsernameLongerThanThirtyCharacters_ShouldBeInvalid()
    {
        var model = CreateValidModel();
        model.Username = new string('a', 31);

        Assert.False(IsValid(model));
    }

    [Fact]
    public void UsernameContainingSpecialCharacters_ShouldBeInvalid()
    {
        var model = CreateValidModel();
        model.Username = "user-name";

        Assert.False(IsValid(model));
    }

    [Fact]
    public void ValidUsername_ShouldBeAccepted()
    {
        var model = CreateValidModel();
        model.Username = "user_name123";

        Assert.True(IsValid(model));
    }

    [Fact]
    public void InvalidEmailFormat_ShouldBeRejected()
    {
        var model = CreateValidModel();
        model.Email = "not-an-email";

        Assert.False(IsValid(model));
    }

    [Fact]
    public void EmailLongerThan254Characters_ShouldBeRejected()
    {
        var model = CreateValidModel();
        model.Email = $"{new string('a', 250)}@example.com";

        Assert.True(model.Email.Length > 254);
        Assert.False(IsValid(model));
    }

    [Fact]
    public void PasswordShorterThanTwelveCharacters_ShouldBeRejected()
    {
        var model = CreateValidModel();
        model.Password = "ShortPass1!";

        Assert.Equal(11, model.Password.Length);
        Assert.False(IsValid(model));
    }

    [Fact]
    public void PasswordOfAtLeastTwelveCharacters_ShouldBeAccepted()
    {
        var model = CreateValidModel();
        model.Password = "ValidPassword1";

        Assert.True(model.Password.Length >= 12);
        Assert.True(IsValid(model));
    }

    private static IndexModel CreateValidModel()
    {
        return new IndexModel(
            null!,
            null!,
            null!)
        {
            Username = "valid_user",
            Email = "user@example.com",
            Password = "ValidPassword1"
        };
    }

    private static bool IsValid(IndexModel model)
    {
        var validationResults = new List<ValidationResult>();

        return Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            validationResults,
            validateAllProperties: true);
    }
}