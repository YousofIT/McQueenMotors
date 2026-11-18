
using McQueenMotors.Application.Constants;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using Moq;
using Xunit;

namespace McQueenMotors.Application.Tests.Unit.Authentication;

public class AuthServiceTests
{
    // TEST 1 - Risk-based Testing
    // Gyldigt login skal returnere token og korrekte brugeroplysninger.

    [Fact]
    public async Task LoginAsync_ValidAdmin_ReturnsTokenAndUserInfo()
    {
        // Arrange
        var identityMock = new Mock<IIdentityService>();
        var tokenMock = new Mock<ITokenService>();

        var user = CreateUser(false);

        identityMock
            .Setup(x => x.ValidateUserAsync(
                "admin@example.test",
                "correct-password"))
            .ReturnsAsync(user);

        tokenMock
            .Setup(x => x.CreateToken(
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                user.SecurityStamp,
                false))
            .Returns("test-token");

        var service = new AuthService(
            identityMock.Object,
            tokenMock.Object);

        var login = new LoginDto
        {
            Email = "admin@example.test",
            Password = "correct-password"
        };

        // Act
        var result = await service.LoginAsync(login);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test-token", result.Token);
        Assert.Equal(user.Name, result.Name);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal(UserRoles.Admin, result.Role);

        tokenMock.Verify(x => x.CreateToken(
            user.Id,
            user.Name,
            user.Email,
            user.Role,
            user.SecurityStamp,
            false),
            Times.Once);
    }

    // TEST 2 - Branch Testing
    // Ugyldigt login må ikke føre til oprettelse af et token.

    [Fact]
    public async Task LoginAsync_InvalidCredentials_ReturnsNull()
    {
        // Arrange
        var identityMock = new Mock<IIdentityService>();
        var tokenMock = new Mock<ITokenService>();

        identityMock
            .Setup(x => x.ValidateUserAsync(
                "admin@example.test",
                "wrong-password"))
            .ReturnsAsync((AuthenticatedUserDto?)null);

        var service = new AuthService(
            identityMock.Object,
            tokenMock.Object);

        var login = new LoginDto
        {
            Email = "admin@example.test",
            Password = "wrong-password"
        };

        // Act
        var result = await service.LoginAsync(login);

        // Assert
        Assert.Null(result);

        tokenMock.Verify(x => x.CreateToken(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<bool>()),
            Times.Never);
    }

    // TEST 3 - Decision Table Testing
    // Krav om adgangskodeskift skal videregives til token-servicen.

    [Fact]
    public async Task LoginAsync_MustChangePassword_PassesFlagToToken()
    {
        // Arrange
        var identityMock = new Mock<IIdentityService>();
        var tokenMock = new Mock<ITokenService>();

        var user = CreateUser(true);

        identityMock
            .Setup(x => x.ValidateUserAsync(
                "admin@example.test",
                "correct-password"))
            .ReturnsAsync(user);

        tokenMock
            .Setup(x => x.CreateToken(
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                user.SecurityStamp,
                true))
            .Returns("password-change-token");

        var service = new AuthService(
            identityMock.Object,
            tokenMock.Object);

        var login = new LoginDto
        {
            Email = "admin@example.test",
            Password = "correct-password"
        };

        // Act
        var result = await service.LoginAsync(login);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("password-change-token", result.Token);

        tokenMock.Verify(x => x.CreateToken(
            user.Id,
            user.Name,
            user.Email,
            user.Role,
            user.SecurityStamp,
            true),
            Times.Once);
    }

    // HJÆLPEMETODE
    // Vi genbruger de samme brugeroplysninger i testene.

    private static AuthenticatedUserDto CreateUser(
        bool mustChangePassword)
    {
        return new AuthenticatedUserDto
        {
            Id = "admin-1",
            Name = "Administrator",
            Email = "admin@example.test",
            Role = UserRoles.Admin,
            SecurityStamp = "test-security-stamp",
            MustChangePassword = mustChangePassword
        };
    }
}
