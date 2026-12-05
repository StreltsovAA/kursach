using kursach.Core;

namespace kursach.Models
{
    public class Match : ObservableObject
    {
        private string _opponent = "";
        public string Opponent
        {
            get => _opponent;
            set
            {
                if (_opponent != value)
                {
                    _opponent = value;
                    OnPropertyChanged(nameof(Opponent));
                }
            }
        }

        private string _date = "";
        public string Date
        {
            get => _date;
            set
            {
                if (_date != value)
                {
                    _date = value;
                    OnPropertyChanged(nameof(Date));
                }
            }
        }

        private string _result = "";
        public string Result
        {
            get => _result;
            set
            {
                if (_result != value)
                {
                    _result = value;
                    OnPropertyChanged(nameof(Result));
                }
            }
        }

        private int _teamScore;
        public int TeamScore
        {
            get => _teamScore;
            set
            {
                if (_teamScore != value)
                {
                    _teamScore = value;
                    OnPropertyChanged(nameof(TeamScore)); // обновить число
                    OnPropertyChanged(nameof(Score)); // обновить строку счета
                }
            }
        }

        private int _opponentScore;
        public int OpponentScore
        {
            get => _opponentScore;
            set
            {
                if (_opponentScore != value)
                {
                    _opponentScore = value;
                    OnPropertyChanged(nameof(OpponentScore)); // обновить число
                    OnPropertyChanged(nameof(Score)); // обновить строку счета
                }
            }
        }

        public string Score
        {
            get { return TeamScore + ":" + OpponentScore; }
        }
    }
}