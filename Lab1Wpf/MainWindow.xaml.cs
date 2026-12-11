using System.Windows;
using Lab1Wpf.ViewModels; 
namespace Lab1Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Устанавливаем DataContext
            DataContext = new MainViewModel();
        }
    }
}