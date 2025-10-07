using System.Threading.Tasks;
using Avalonia.Controls;
using AvoloniaSecondProject1.Data;
using AvoloniaSecondProject1.Models;
using AvoloniaSecondProject1.ViewModels;

namespace AvoloniaSecondProject1.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            YA_CHMO.Content = new Users();

        }
        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            YA_CHMO.Content = new Users();
        }
        private async void Button_Click2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            YA_CHMO.Content = new Items();
        }
        private async void Button_Click3(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            YA_CHMO.Content = new Baskets_of_KFC();
        }



    }
}