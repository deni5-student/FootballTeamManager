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
        Assert.Equal(3, service.Matches.Count);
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
    [Fact]
    public void SignUpForMatch_ValidPlayer_AddsPlayerOnce()
    {
        // Arrange
        var service = new TeamService();
        var match = service.CreateMatch("FCK", DateTime.Now.AddDays(3));
        var player = service.Login("jane", "1234")!;

        // Act
        service.SignUpForMatch(match.Id, player);
        service.SignUpForMatch(match.Id, player); // Tester at dubletter ignoreres

        // Assert
        Assert.Single(match.SignedUpPlayers);
        Assert.Equal(player.Id, match.SignedUpPlayers[0].Id);
    }

    [Fact]
    public void CancelSignUp_SignedUpPlayer_RemovesPlayer()
    {
        // Arrange
        var service = new TeamService();
        var match = service.CreateMatch("FCK", DateTime.Now.AddDays(3));
        var player = service.Login("jane", "1234")!;
        service.SignUpForMatch(match.Id, player);

        // Act
        service.CancelSignUp(match.Id, player);

        // Assert
        Assert.Empty(match.SignedUpPlayers);
    }

    [Fact]
    public void SignUpAndCancel_LockedMatch_ThrowsInvalidOperationException()
    {
        // Arrange
        var service = new TeamService();
        var match = service.CreateMatch("FCK", DateTime.Now.AddDays(3));
        var player = service.Login("jane", "1234")!;
        match.IsLocked = true;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => service.SignUpForMatch(match.Id, player));
        Assert.Throws<InvalidOperationException>(() => service.CancelSignUp(match.Id, player));
    }

    [Fact]
    public void ConfirmAndLockLineup_ValidSignedUpPlayers_LocksMatchAndSetsSelectedPlayers()
    {
        // Arrange
        var service = new TeamService();
        var match = service.CreateMatch("Brøndby", DateTime.Now.AddDays(5));
        var jane = service.Login("jane", "1234")!;
        var bob = service.Login("bob", "1234")!;
        service.SignUpForMatch(match.Id, jane);
        service.SignUpForMatch(match.Id, bob);

        // Act
        service.ConfirmAndLockLineup(match.Id, new[] { jane });

        // Assert
        Assert.True(match.IsLocked);
        Assert.Single(match.SelectedPlayers);
        Assert.Equal(jane.Id, match.SelectedPlayers[0].Id);
    }

    [Fact]
    public void ConfirmAndLockLineup_PlayerNotSignedUp_ThrowsInvalidOperationException()
    {
        // Arrange
        var service = new TeamService();
        var match = service.CreateMatch("Brøndby", DateTime.Now.AddDays(5));
        var jane = service.Login("jane", "1234")!;
        var lucas = service.Login("lucas", "1234")!;
        service.SignUpForMatch(match.Id, jane);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            service.ConfirmAndLockLineup(match.Id, new[] { jane, lucas }));
    }


}