using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using kursach.Commands;
using kursach.Models;
using kursach.Services;
using kursach.Views;

namespace kursach.ViewModels
{
    public class TournamentViewModel
    {
        public ObservableCollection<Team> Teams
        {
            get { return MockDataService.Teams; }
        }

        public ObservableCollection<TournamentSlot> FirstRound
        {
            get { return MockDataService.FirstRound; }
        }

        public ObservableCollection<TournamentSlot> SemiFinal
        {
            get { return MockDataService.SemiFinal; }
        }

        public ObservableCollection<TournamentSlot> Final
        {
            get { return MockDataService.Final; }
        }

        public TournamentSlot ChampionSlot
        {
            get { return MockDataService.ChampionSlot; }
        }

        public string UserRole { get; }
        public bool IsAdmin { get; }

        public ICommand OpenTeamsCommand { get; }

        public TournamentViewModel(string role)
        {
            UserRole = role;
            IsAdmin = role == "Admin";
            OpenTeamsCommand = new RelayCommand(_ => OpenTeams()); 
        }

        private void OpenTeams()  // Открыть окно "Команды и игроки" и закрыть текущее окно сетки
        {
            MainWindow mainWindow = new MainWindow(UserRole);
            mainWindow.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window is TournamentWindow)
                {
                    window.Close();
                    break;
                }
            }
        }
    }
}