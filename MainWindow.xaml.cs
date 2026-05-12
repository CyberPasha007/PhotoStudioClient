using System.Windows;
using System.Windows.Controls;

namespace PhotoStudioClient
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainTabs.SelectedIndex = 0;
        }

        private void ShowHalls_Click(object sender, RoutedEventArgs e)
        {
            MainTabs.SelectedIndex = 1;
        }

        private void BookNow_Click(object sender, RoutedEventArgs e)
        {
            MainTabs.SelectedIndex = 6;
        }

        private void SendContactRequest_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ContactNameTextBox.Text))
            {
                MessageBox.Show("Введите имя.", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(ContactPhoneTextBox.Text))
            {
                MessageBox.Show("Введите телефон.", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(ContactEmailTextBox.Text))
            {
                MessageBox.Show("Введите email.", "Ошибка");
                return;
            }

            if (ContactDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату.", "Ошибка");
                return;
            }

            string room = GetComboBoxValue(ContactRoomComboBox);
            string type = GetComboBoxValue(ContactTypeComboBox);

            ContactResultTextBlock.Text =
                $"Заявка сформирована.\n" +
                $"Клиент: {ContactNameTextBox.Text}\n" +
                $"Телефон: {ContactPhoneTextBox.Text}\n" +
                $"Email: {ContactEmailTextBox.Text}\n" +
                $"Дата: {ContactDatePicker.SelectedDate.Value:dd.MM.yyyy}\n" +
                $"Зал: {room}\n" +
                $"Тип съемки: {type}\n" +
                $"Комментарий: {ContactCommentTextBox.Text}";
        }

        private string GetComboBoxValue(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem item)
            {
                return item.Content?.ToString() ?? "Не выбрано";
            }

            return "Не выбрано";
        }
    }
}