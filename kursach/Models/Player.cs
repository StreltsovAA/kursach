using System.Collections.ObjectModel;
using kursach.Core;

namespace kursach.Models
{
    public class Player : ObservableObject
    {
        public int Id { get; set; }

        private string _name = "";
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public ObservableCollection<Match> MatchHistory { get; } = new ObservableCollection<Match>();
    }
}