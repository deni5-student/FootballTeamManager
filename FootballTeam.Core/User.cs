using System;
using System.Collections.Generic;
using System.Text;

namespace FootballTeam.Core
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }

    public User(int id, string name, string username, string password, UserRole role)
        {
            Id = id;
            Name = name;
            Username = username;
            Password = password;
            Role = role;
        }
    }
}
