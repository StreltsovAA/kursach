using System.Windows;
using kursach.ViewModels;

namespace kursach.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(string role)
        {
            InitializeComponent();
            DataContext = new MainViewModel(role);
        }
    }
}