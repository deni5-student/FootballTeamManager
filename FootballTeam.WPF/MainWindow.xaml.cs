using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FootballTeam.Core;

namespace FootballTeam.WPF;

public partial class MainWindow : Window
{
    private readonly TeamService _teamService = new();
    private User? _currentUser;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var user = _teamService.Login(UsernameBox.Text, PasswordBox.Password);
        if (user == null)
        {
            LoginErrorText.Text = "Forkert brugernavn eller kodeord!";
            return;
        }

        _currentUser = user;
        LoginErrorText.Text = "";
        UsernameBox.Text = "";
        PasswordBox.Password = "";
        LoginPanel.Visibility = Visibility.Collapsed;

        if (user.Role == UserRole.Player)
        {
            PlayerWelcomeText.Text = $"Velkommen, {user.Name} (Spiller)";
            PlayerPanel.Visibility = Visibility.Visible;
            RefreshPlayerMatches();
        }
        else
        {
            CoachWelcomeText.Text = $"Velkommen, {user.Name} (Træner)";
            CoachPanel.Visibility = Visibility.Visible;
        }
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        _currentUser = null;
        PlayerPanel.Visibility = Visibility.Collapsed;
        CoachPanel.Visibility = Visibility.Collapsed;
        LoginPanel.Visibility = Visibility.Visible;
    }

    private void RefreshPlayerMatches()
    {
        if (_currentUser == null) return;

        int selectedIndex = PlayerMatchesList.SelectedIndex;
        PlayerMatchesList.Items.Clear();

        foreach (var m in _teamService.Matches)
        {
            bool isSelected = m.SelectedPlayers.Any(p => p.Id == _currentUser.Id);
            bool isSignedUp = m.SignedUpPlayers.Any(p => p.Id == _currentUser.Id);

            string status = m.IsLocked
                ? (isSelected ? "🔒 LOCKED IN (Udtaget!)" : "🔒 Låst (Ikke udtaget)")
                : (isSignedUp ? "✅ Tilmeldt" : "⚪ Ikke tilmeldt");

            PlayerMatchesList.Items.Add(new ListBoxItem
            {
                Content = $"{m.MatchDate:dd-MM-yyyy HH:mm}  |  Modstander: {m.Opponent}  |  Status: {status}",
                Tag = m
            });
        }

        if (selectedIndex >= 0 && selectedIndex < PlayerMatchesList.Items.Count)
            PlayerMatchesList.SelectedIndex = selectedIndex;
        else if (PlayerMatchesList.Items.Count > 0)
            PlayerMatchesList.SelectedIndex = 0;

        UpdatePlayerButtons();
    }

    private Match? GetSelectedPlayerMatch() =>
        (PlayerMatchesList.SelectedItem as ListBoxItem)?.Tag as Match;

    private void PlayerMatchesList_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        UpdatePlayerButtons();

    private void UpdatePlayerButtons()
    {
        var match = GetSelectedPlayerMatch();
        if (match == null || _currentUser == null)
        {
            SignUpBtn.IsEnabled = false;
            CancelSignUpBtn.IsEnabled = false;
            return;
        }

        if (match.IsLocked)
        {
            SignUpBtn.IsEnabled = false;
            CancelSignUpBtn.IsEnabled = false;
            bool lockedIn = match.SelectedPlayers.Any(p => p.Id == _currentUser.Id);
            PlayerStatusText.Text = lockedIn ? "Du er LOCKED IN til kampen!" : "Holdet er låst af træneren.";
            PlayerStatusText.Foreground = lockedIn ? Brushes.Green : Brushes.DarkRed;
        }
        else
        {
            bool isSignedUp = match.SignedUpPlayers.Any(p => p.Id == _currentUser.Id);
            SignUpBtn.IsEnabled = !isSignedUp;
            CancelSignUpBtn.IsEnabled = isSignedUp;
            PlayerStatusText.Text = isSignedUp ? "Du er meldt til kampen." : "Meld dig til hvis du kan spille.";
            PlayerStatusText.Foreground = Brushes.Black;
        }
    }

    private void SignUpButton_Click(object sender, RoutedEventArgs e)
    {
        var match = GetSelectedPlayerMatch();
        if (match == null || _currentUser == null) return;

        try
        {
            _teamService.SignUpForMatch(match.Id, _currentUser);
            RefreshPlayerMatches();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Bemærk");
        }
    }

    private void CancelSignUpButton_Click(object sender, RoutedEventArgs e)
    {
        var match = GetSelectedPlayerMatch();
        if (match == null || _currentUser == null) return;

        try
        {
            _teamService.CancelSignUp(match.Id, _currentUser);
            RefreshPlayerMatches();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Bemærk");
        }
    }
}