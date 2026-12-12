using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using kursach.Commands;
using kursach.Core;
using kursach.Models;
using kursach.Services;
using kursach.Views;

namespace kursach.ViewModels
{
    public class TournamentViewModel : ObservableObject
    {
        private bool _updating;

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

        private string _saveStatus = "";
        public string SaveStatus
        {
            get => _saveStatus;
            set
            {
                if (_saveStatus != value)
                {
                    _saveStatus = value;
                    OnPropertyChanged(nameof(SaveStatus));
                }
            }
        }

        public ICommand OpenTeamsCommand { get; }
        public ICommand SaveResultsCommand { get; }

        public TournamentViewModel(string role)
        {
            UserRole = role;
            IsAdmin = role == "Admin";

            OpenTeamsCommand = new RelayCommand(_ => OpenTeams());
            SaveResultsCommand = new RelayCommand(_ => SaveResults(), _ => IsAdmin && ChampionSlot.SelectedTeam != null);

            Subscribe(FirstRound);
            Subscribe(SemiFinal);
            Subscribe(Final);
            ChampionSlot.PropertyChanged += OnSlotChanged;

            UpdateBracket();
        }

        private void Subscribe(ObservableCollection<TournamentSlot> slots)
        {
            foreach (TournamentSlot slot in slots)
                slot.PropertyChanged += OnSlotChanged;
        }

        private void OnSlotChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Score" || e.PropertyName == "SelectedTeam")
            {
                SaveStatus = "";
                UpdateBracket();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Пересчитать победителей всех пар сверху вниз
        private void UpdateBracket()
        {
            if (_updating) return;
            _updating = true;

            for (int i = 0; i < 4; i++)
                SemiFinal[i].SelectedTeam = GetWinner(FirstRound[i * 2], FirstRound[i * 2 + 1]);

            for (int i = 0; i < 2; i++)
                Final[i].SelectedTeam = GetWinner(SemiFinal[i * 2], SemiFinal[i * 2 + 1]);

            ChampionSlot.SelectedTeam = GetWinner(Final[0], Final[1]);

            _updating = false;
        }

        // Победитель пары: больше голов; ничья или пустая клетка — победителя нет
        private Team GetWinner(TournamentSlot a, TournamentSlot b)
        {
            if (a.SelectedTeam == null || b.SelectedTeam == null) return null;
            if (a.Score == b.Score) return null;
            if (a.Score > b.Score) return a.SelectedTeam;
            return b.SelectedTeam;
        }

        private void SaveResults()
        {
            SaveRound(1, FirstRound);
            SaveRound(2, SemiFinal);
            SaveRound(3, Final);

            int? championId = null;
            if (ChampionSlot.SelectedTeam != null)
                championId = ChampionSlot.SelectedTeam.Id;
            DatabaseService.SaveSlot(4, 0, championId, 0);

            SaveStatus = "Результаты сохранены в базу";
        }

        private void SaveRound(int round, ObservableCollection<TournamentSlot> slots)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                TournamentSlot slot = slots[i];
                int? teamId = null;
                if (slot.SelectedTeam != null)
                    teamId = slot.SelectedTeam.Id;
                DatabaseService.SaveSlot(round, i, teamId, slot.Score);
            }
        }

        private void OpenTeams()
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