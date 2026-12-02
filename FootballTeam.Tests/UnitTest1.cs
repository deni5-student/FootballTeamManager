using FootballTeam.Core;

namespace FootballTeam.Tests;

public class TeamServiceTests
{
    [Fact]
    public void Login_ValidCoachCredentials_ReturnsCoachUser()
    {
        // Arrange
        var service = new TeamService();

        // Act
        var user = service.Login("john", "1234");

        // Assert
        Assert.NotNull(user);
        Assert.Equal(UserRole.Coach, user.Role);
        Assert.Equal("John Coach", user.Name);
    }

    [Fact]
    public void Login_ValidPlayerCredentials_ReturnsPlayerUser()
    {
        // Arrange
        var service = new TeamService();

        // Act
        var user = service.Login("jane", "1234");

        // Assert
        Assert.NotNull(user);
        Assert.Equal(UserRole.Player, user.Role);
    }

    [Theory]
    [InlineData("coach", "forkert")]
    [InlineData("ukendt", "1234")]
    [InlineData("", "1234")]
    public void Login_InvalidCredentials_ReturnsNull(string username, string password)
    {
        // Arrange
        var service = new TeamService();

        // Act
        var user = service.Login(username, password);

        // Assert
        Assert.Null(user);
    }
}