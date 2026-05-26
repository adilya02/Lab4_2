using Lab_4._1.ViewModel;
using System.Windows;

namespace Lab_4._1.View
{
    public partial class WindowEmployee : Window
    {
        public WindowEmployee()
        {
            InitializeComponent();
            DataContext = new PersonViewModel();
        }
    }
}