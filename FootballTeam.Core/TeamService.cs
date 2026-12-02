using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace FootballTeam.Core;

public enum UserRole
{
    Coach,
    Player,
}

public class TeamService
{
    private readonly List<User> _users = new()
    {
        new User(1, "John Coach", "john", "1234", UserRole.Coach),
        new User(2, "Jane Smith", "jane", "1234", UserRole.Player),
        new User(3, "Bob Johnson", "bob", "1234", UserRole.Player),
        new User(4, "Lucas", "lucas", "1234", UserRole.Player),
        new User(5, "Emma", "emma", "1234", UserRole.Player)
    };

    public IReadOnlyList<User> Users => _users.AsReadOnly();

    public User? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }
        return _users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) && u.Password == password);
    }
    public IReadOnlyList<Match> Matches => _matches.AsReadOnly();

    public Match CreateMatch(string opponent, DateTime matchDate)
    {
        if (string.IsNullOrWhiteSpace(opponent))
        {
            throw new ArgumentException("Modstander skal udfyldes.", nameof(opponent));
        }

        var match = new Match(_matches.Count + 1, opponent.Trim(), matchDate);
        _matches.Add(match);
        return match;
    }

    public void SignUpForMatch(int matchId, User player)
    {
        var match = _matches.FirstOrDefault(m => m.Id == matchId)
            ?? throw new ArgumentException("Kampen blev ikke fundet.", nameof(matchId));

        if (match.IsLocked)
        {
            throw new InvalidOperationException("Kampen er låst – tilmelding er lukket.");
        }

        if (!match.SignedUpPlayers.Any(p => p.Id == player.Id))
        {
            match.SignedUpPlayers.Add(player);
        }
    }

    public void CancelSignUp(int matchId, User player)
    {
        var match = _matches.FirstOrDefault(m => m.Id == matchId)
            ?? throw new ArgumentException("Kampen blev ikke fundet.", nameof(matchId));

        if (match.IsLocked)
        {
            throw new InvalidOperationException("Kampen er låst – framelding er lukket.");
        }

        match.SignedUpPlayers.RemoveAll(p => p.Id == player.Id);
    }
    public void ConfirmAndLockLineup(int matchId, IEnumerable<User> selectedPlayers)
    {
        var match = _matches.FirstOrDefault(m => m.Id == matchId)
            ?? throw new ArgumentException("Kampen blev ikke fundet.", nameof(matchId));

        var playersList = selectedPlayers.ToList();

        // Acceptkriterie 3: Kun tilmeldte spillere kan udtages
        if (playersList.Any(p => !match.SignedUpPlayers.Any(s => s.Id == p.Id)))
        {
            throw new InvalidOperationException("Kun spillere der har meldt sig til kampen kan udtages.");
        }

        match.SelectedPlayers.Clear();
        match.SelectedPlayers.AddRange(playersList);
        match.IsLocked = true;
    }

    private readonly List<Match> _matches = new()
{
    new Match(1, "AGF", DateTime.Today.AddDays(4).AddHours(18)),
    new Match(2, "FC Midtjylland", DateTime.Today.AddDays(11).AddHours(19))
};


}