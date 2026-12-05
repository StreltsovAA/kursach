using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using kursach.Commands;
using kursach.Core;
using kursach.Models;
using kursach.Services;
using kursach.Views;

namespace kursach.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Team> Teams
        {
            get { return MockDataService.Teams; }
        }

        public string UserRole { get; }

        private Team _selectedTeam; 
        public Team SelectedTeam
        {
            get => _selectedTeam;
            set
            {
                if (_selectedTeam != value)
                {
                    _selectedTeam = value;
                    OnPropertyChanged(nameof(SelectedTeam));
                    SelectedPlayer = null;
                }
            }
        }

        private Player _selectedPlayer;
        public Player SelectedPlayer
        {
            get => _selectedPlayer;
            set
            {
                if (_selectedPlayer != value)
                {
                    _selectedPlayer = value;
                    OnPropertyChanged(nameof(SelectedPlayer));
                }
            }
        }

        // Команды для кнопок
        public ICommand AddTeamCommand { get; }
        public ICommand RemoveTeamCommand { get; }
        public ICommand AddPlayerCommand { get; }
        public ICommand RemovePlayerCommand { get; }
        public ICommand BackToBracketCommand { get; }

        public MainViewModel(string role)
        {
            UserRole = role;

            // привязка команд к методам 
            AddTeamCommand = new RelayCommand(_ => AddTeam(), _ => role == "Admin");
            RemoveTeamCommand = new RelayCommand(_ => RemoveTeam(), _ => role == "Admin" && SelectedTeam != null);
            AddPlayerCommand = new RelayCommand(_ => AddPlayer(), _ => role == "Admin" && SelectedTeam != null);
            RemovePlayerCommand = new RelayCommand(_ => RemovePlayer(), _ => role == "Admin" && SelectedPlayer != null);
            BackToBracketCommand = new RelayCommand(_ => BackToBracket());
        }

        private void BackToBracket() // Открыть окно турнирной сетки и закрыть текущее
        {
            TournamentWindow tournamentWindow = new TournamentWindow(UserRole);
            tournamentWindow.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow)
                {
                    window.Close();
                    break;
                }
            }
        }

        private void AddTeam()
        {
            var team = new Team { TeamName = $"Команда {Teams.Count + 1}" };
            Teams.Add(team);
            SelectedTeam = team;
        }

        private void RemoveTeam()
        {
            if (SelectedTeam != null)
                Teams.Remove(SelectedTeam);
        }

        private void AddPlayer()
        {
            if (SelectedTeam == null) return;
            var player = new Player { Name = $"Игрок {SelectedTeam.Players.Count + 1}" };
            SelectedTeam.Players.Add(player);
            SelectedPlayer = player;
        }

        private void RemovePlayer()
        {
            if (SelectedTeam == null || SelectedPlayer == null) return;
            SelectedTeam.Players.Remove(SelectedPlayer);
        }
    }
}