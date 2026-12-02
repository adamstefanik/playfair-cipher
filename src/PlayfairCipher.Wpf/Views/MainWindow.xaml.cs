using System.Windows;
using PlayfairCipher.Wpf.ViewModels;

namespace PlayfairCipher.Wpf.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
