namespace FootballTeam.Core;

public class Match
{
    public int Id { get; set; }
    public string Opponent { get; set; }
    public DateTime MatchDate { get; set; }
    public bool IsLocked { get; set; } = false;
    public List<User> SignedUpPlayers { get; } = new();

    public Match(int id, string opponent, DateTime matchDate)
    {
        Id = id;
        Opponent = opponent;
        MatchDate = matchDate;
    }
    public List<User> SelectedPlayers { get; } = new();

}