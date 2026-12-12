
using SafeVault.Security;
using Xunit;

namespace SafeVault.Tests;

public class XssTests
{
    [Fact]
    public void TestXssInput()
    {
        // Arrange
        string maliciousInput = "<script>alert('XSS');</script>";

        // Act
        bool isValid =
            InputValidator.IsValidXSSInput(maliciousInput);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void NormalUsername_ShouldBeValid()
    {
        Assert.True(InputValidator.IsValidXSSInput("aparna123"));
    }

    [Fact]
    public void EmptyInput_ShouldBeInvalid()
    {
        Assert.False(InputValidator.IsValidXSSInput(""));
    }

}
