using System.Windows;

namespace kursach.Views
{
    public partial class InputDialog : Window
    {
        // Сюда кладём ответ; снаружи только читается
        public string InputText { get; private set; }

        public InputDialog(string title, string prompt, string defaultValue)
        {
            InitializeComponent();
            Title = title;               // заголовок окна
            PromptText.Text = prompt;    // подсказка над полем
            InputTextBox.Text = defaultValue; // готовый текст (для переименования)
            InputTextBox.SelectAll();    // выделить весь текст: удобно сразу печатать
            InputTextBox.Focus();        // курсор в поле
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            string text = InputTextBox.Text.Trim(); // убрать пробелы по краям
            if (text.Length == 0)
                return; // пусто — окно остаётся открытым

            InputText = text;      // запоминаем ответ
            DialogResult = true;   // "пользователь согласился" (работает только при ShowDialog)
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; // "пользователь передумал"
            Close();
        }
    }
}