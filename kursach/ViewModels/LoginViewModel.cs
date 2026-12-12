using System.Windows;
using System.Windows.Input;
using kursach.Commands;
using kursach.Core;
using kursach.Services;
using kursach.Views;

namespace kursach.ViewModels
{
    public class LoginViewModel : ObservableObject
    {
        private string _login = "";
        public string Login
        {
            get => _login;
            set
            {
                if (_login != value)
                {
                    _login = value;
                    OnPropertyChanged(nameof(Login));
                }
            }
        }

        private string _password = "";
        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));
                }
            }
        }

        private string _errorMessage = "";
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged(nameof(ErrorMessage));
                }
            }
        }

        public ICommand LoginAsAdminCommand { get; }
        public ICommand LoginAsUserCommand { get; }

        public LoginViewModel()
        {
            LoginAsAdminCommand = new RelayCommand(_ => LoginAsAdmin());
            LoginAsUserCommand = new RelayCommand(_ => OpenTournamentWindow("User"));
        }

        private void LoginAsAdmin()
        {
            string role = DatabaseService.Authenticate(Login, Password);

            if (role == "Admin") 
            {
                OpenTournamentWindow("Admin");
            }
            else
            {
                ErrorMessage = "Неверный логин или пароль"; 
            }
        }

        private void OpenTournamentWindow(string role)
        {
            MockDataService.LoadFromDatabase(); 

            TournamentWindow tournamentWindow = new TournamentWindow(role); // создать окно сетки
            tournamentWindow.Show();                                        // показать 

            // Закрыть окно авторизации
            foreach (Window window in Application.Current.Windows)
            {
                if (window is LoginView)
                {
                    window.Close();
                    break;
                }
            }
        }
    }
}