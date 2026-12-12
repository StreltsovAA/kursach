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

        public ICommand AddTeamCommand { get; }
        public ICommand EditTeamCommand { get; }
        public ICommand RemoveTeamCommand { get; }
        public ICommand AddPlayerCommand { get; }
        public ICommand EditPlayerCommand { get; }
        public ICommand RemovePlayerCommand { get; }
        public ICommand BackToBracketCommand { get; }

        public MainViewModel(string role)
        {
            UserRole = role;

            AddTeamCommand = new RelayCommand(_ => AddTeam(), _ => role == "Admin");
            EditTeamCommand = new RelayCommand(_ => EditTeam(), _ => role == "Admin" && SelectedTeam != null);
            RemoveTeamCommand = new RelayCommand(_ => RemoveTeam(), _ => role == "Admin" && SelectedTeam != null);
            AddPlayerCommand = new RelayCommand(_ => AddPlayer(), _ => role == "Admin" && SelectedTeam != null);
            EditPlayerCommand = new RelayCommand(_ => EditPlayer(), _ => role == "Admin" && SelectedPlayer != null);
            RemovePlayerCommand = new RelayCommand(_ => RemovePlayer(), _ => role == "Admin" && SelectedPlayer != null);
            BackToBracketCommand = new RelayCommand(_ => BackToBracket());
        }

        private void AddTeam()
        {
            string name = DialogService.ShowInput("Новая команда", "Название команды:", "");
            if (name == null) return;

            int id = DatabaseService.AddTeam(name);
            Team team = new Team { Id = id, TeamName = name };
            Teams.Add(team);
            SelectedTeam = team;
        }

        private void EditTeam()
        {
            if (SelectedTeam == null) return;

            string name = DialogService.ShowInput("Изменение команды", "Новое название команды:", SelectedTeam.TeamName);
            if (name == null) return;

            DatabaseService.UpdateTeam(SelectedTeam.Id, name);
            SelectedTeam.TeamName = name;
        }

        private void RemoveTeam()
        {
            if (SelectedTeam == null) return;

            DatabaseService.DeleteTeam(SelectedTeam.Id);
            ClearTeamFromSlots(SelectedTeam);
            Teams.Remove(SelectedTeam);
        }

        private void AddPlayer()
        {
            if (SelectedTeam == null) return;

            string name = DialogService.ShowInput("Новый игрок", "Имя игрока:", "");
            if (name == null) return;

            int id = DatabaseService.AddPlayer(SelectedTeam.Id, name);
            Player player = new Player { Id = id, Name = name };
            SelectedTeam.Players.Add(player);
            SelectedPlayer = player;
        }

        private void EditPlayer()
        {
            if (SelectedPlayer == null || SelectedTeam == null) return;

            PlayerEditResult result = DialogService.ShowPlayerEdit(SelectedPlayer.Name, SelectedTeam, Teams);
            if (result == null) return;

            Player player = SelectedPlayer;
            Team oldTeam = SelectedTeam;

            DatabaseService.UpdatePlayer(player.Id, result.Name);
            player.Name = result.Name;

            if (result.Team != oldTeam)
            {
                DatabaseService.MovePlayer(player.Id, result.Team.Id);
                oldTeam.Players.Remove(player);
                result.Team.Players.Add(player);
                SelectedTeam = result.Team;
                SelectedPlayer = player;
            }
        }

        private void RemovePlayer()
        {
            if (SelectedTeam == null || SelectedPlayer == null) return;

            DatabaseService.DeletePlayer(SelectedPlayer.Id);
            SelectedTeam.Players.Remove(SelectedPlayer);
        }

        // Обнулить клетки сетки, где стояла удалённая команда
        private void ClearTeamFromSlots(Team team)
        {
            ClearInSlots(MockDataService.FirstRound, team);
            ClearInSlots(MockDataService.SemiFinal, team);
            ClearInSlots(MockDataService.Final, team);

            if (MockDataService.ChampionSlot.SelectedTeam == team)
                MockDataService.ChampionSlot.SelectedTeam = null;
        }

        private void ClearInSlots(ObservableCollection<TournamentSlot> slots, Team team)
        {
            foreach (TournamentSlot slot in slots)
            {
                if (slot.SelectedTeam == team)
                    slot.SelectedTeam = null;
            }
        }

        private void BackToBracket()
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
    }
}