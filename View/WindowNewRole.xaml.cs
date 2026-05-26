using System.Windows;
using Lab_4._1.Model;

namespace Lab_4._1.View
{
    public partial class WindowNewRole : Window
    {
        public WindowNewRole()
        {
            InitializeComponent();
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что DataContext содержит объект Role
            if (DataContext is Role role)
            {
                // Убираем лишние пробелы
                role.NameRole = role.NameRole?.Trim();

                // Проверяем, что название должности не пустое
                if (string.IsNullOrWhiteSpace(role.NameRole))
                {
                    MessageBox.Show("Введите наименование должности!",
                                  "Предупреждение",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    return;
                }

                // ВАЖНО: устанавливаем DialogResult = true
                DialogResult = true;

                // Закрываем окно
                this.Close();
            }
        
        }
    }

}