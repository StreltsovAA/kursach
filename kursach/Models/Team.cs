using System.Collections.ObjectModel;
using kursach.Core;

namespace kursach.Models
{
    public class Team : ObservableObject
    {
        public int Id { get; set; }

        private string _teamName = "";
        public string TeamName
        {
            get => _teamName;
            set
            {
                if (_teamName != value)
                {
                    _teamName = value;
                    OnPropertyChanged(nameof(TeamName));
                }
            }
        }

        public ObservableCollection<Player> Players { get; } = new ObservableCollection<Player>();

        public ObservableCollection<Match> MatchHistory { get; } = new ObservableCollection<Match>();
    }
}