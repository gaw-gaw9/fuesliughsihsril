using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvoloniaSecondProject1.Models;
using AvoloniaSecondProject1.ViewModels;
using System.Linq;

namespace AvoloniaSecondProject1;

public partial class Baskets_of_KFC : UserControl
{
    public Baskets_of_KFC()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
       
    }

    private async void Button_Click0_0(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        UserVaribleData.selectedBsketInMainWindow = null;

        var selectedBsketInMainWindow = new CreateAndChengeItem();
        var parent = this.VisualRoot as Window;
        await selectedBsketInMainWindow.ShowDialog(parent);

        var viewModel = DataContext as MainWindowViewModel;
        viewModel.RefreshData();
    }
}