using Lab_4._1.Model;
using Lab_4._1.ViewModel;
using System.Windows;

namespace Lab_4._1.View
{
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();
            CbRole.ItemsSource = new RoleViewModel().ListRole;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var person = DataContext as PersonDPO;
            if (person != null)
            {
                person.FirstName = TbFirstName.Text;
                person.LastName = TbLastName.Text;


                if (DpBirthday.SelectedDate.HasValue)
                {
                    person.Birthday = DpBirthday.SelectedDate.Value.ToString("dd.MM.yyyy");
                }

                if (CbRole.SelectedItem is Role selectedRole)
                {
                    person.RoleName = selectedRole.NameRole;
                }
            }
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}