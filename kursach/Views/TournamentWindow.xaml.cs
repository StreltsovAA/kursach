using System.Windows;
using kursach.ViewModels;

namespace kursach.Views
{
    public partial class TournamentWindow : Window
    {
        public TournamentWindow(string role)
        {
            InitializeComponent();
            DataContext = new TournamentViewModel(role);
        }
    }
}