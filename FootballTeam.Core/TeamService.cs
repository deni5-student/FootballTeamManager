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
}