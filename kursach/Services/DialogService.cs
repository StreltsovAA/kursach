using System.Collections.ObjectModel;
using kursach.Models;
using kursach.Views;

namespace kursach.Services
{
    // результат окна изменения игрока: новое имя и новая команда
    public class PlayerEditResult
    {
        public string Name { get; set; }
        public Team Team { get; set; }
    }

    // Сервис диалогов: создание и показ окон находится здесь
    public static class DialogService
    {
        // окно ввода одной строки; текст или null при отмене
        public static string ShowInput(string title, string prompt, string defaultValue)
        {
            InputDialog dialog = new InputDialog(title, prompt, defaultValue);

            if (dialog.ShowDialog() == true)
                return dialog.InputText;

            return null;
        }

        // окно изменения игрока; результат или null при отмене
        public static PlayerEditResult ShowPlayerEdit(string name, Team currentTeam, ObservableCollection<Team> teams)
        {
            PlayerEditDialog dialog = new PlayerEditDialog(name, currentTeam, teams);

            if (dialog.ShowDialog() == true)
            {
                PlayerEditResult result = new PlayerEditResult();
                result.Name = dialog.PlayerName;
                result.Team = dialog.SelectedTeam;
                return result;
            }

            return null;
        }
    }
}