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

    [Fact]
    public void CreateMatch_ValidInput_AddsMatchToList()
    {
        // Arrange
        var service = new TeamService();
        var date = new DateTime(2026, 12, 10, 18, 30, 0);

        // Act
        var match = service.CreateMatch("AGF", date);

        // Assert
        Assert.Single(service.Matches);
        Assert.Equal("AGF", match.Opponent);
        Assert.Equal(date, match.MatchDate);
        Assert.False(match.IsLocked);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateMatch_EmptyOpponent_ThrowsArgumentException(string invalidOpponent)
    {
        // Arrange
        var service = new TeamService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.CreateMatch(invalidOpponent, DateTime.Now));
    }
}