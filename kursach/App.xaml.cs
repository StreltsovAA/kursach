using System.Windows;
using kursach.Services;

namespace kursach
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DatabaseService.Initialize();// создать файл базы, таблицы и демо-данные
        }
    }
}