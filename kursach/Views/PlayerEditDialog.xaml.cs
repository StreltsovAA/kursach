using System.Collections.Generic;
using System.Windows;
using kursach.Models;

namespace kursach.Views
{
    public partial class PlayerEditDialog : Window
    {
        public string PlayerName { get; private set; }
        public Team SelectedTeam { get; private set; }

        public PlayerEditDialog(string name, Team currentTeam, IEnumerable<Team> teams)
        {
            InitializeComponent();
            NameBox.Text = name;
            TeamBox.ItemsSource = teams;
            TeamBox.SelectedItem = currentTeam;
            NameBox.SelectAll();
            NameBox.Focus();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            string text = NameBox.Text.Trim();
            if (text.Length == 0)
                return;
            if (TeamBox.SelectedItem == null)
                return;

            PlayerName = text;
            SelectedTeam = (Team)TeamBox.SelectedItem;
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}