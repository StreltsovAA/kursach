using kursach.Core;

namespace kursach.Models
{
    public class TournamentSlot : ObservableObject
    {
        public int? SelectedTeamId { get; set; }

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
                }
            }
        }
    }
}