using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Связь View с ViewModel
            DataContext = new MainViewModel();
        }
    }
}