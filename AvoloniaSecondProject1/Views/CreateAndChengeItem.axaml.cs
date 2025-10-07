using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvoloniaSecondProject1.Data;
using AvoloniaSecondProject1.Models;
using AvoloniaSecondProject1.ViewModels;
using System.Linq;

namespace AvoloniaSecondProject1;

public partial class CreateAndChengeItem : Window
{
    public CreateAndChengeItem()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
        if (UserVaribleData.selectedUserInMainWindow == null) return;

        NameText.Text = UserVaribleData.selectedItemOutMainWindow.Name;
        CostText.Text = UserVaribleData.selectedItemOutMainWindow.Cost.ToString();
        DerscriptionText.Text = UserVaribleData.selectedItemOutMainWindow.Derscription;
        

        var userLogin = App.DbContext.Items.FirstOrDefault(x => x.ItemId == UserVaribleData.selectedItemOutMainWindow.ItemId);

        if (userLogin == null) return;
        
            userLogin.Name = NameText.Text;
            userLogin.Derscription = DerscriptionText.Text;
            userLogin.Cost = int.Parse(CostText.Text);
        
    }

    private void Button_Click11111111(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        if (string.IsNullOrEmpty(NameText.Text) || 
            string.IsNullOrEmpty(CostText.Text) || 
            string.IsNullOrEmpty(DerscriptionText.Text))
        {
            return;

        }


        if (UserVaribleData.selectedUserInMainWindow != null)
        {
            var idItem = UserVaribleData.selectedItemOutMainWindow.ItemId;
            var thisItem = App.DbContext.Items.FirstOrDefault(x => x.ItemId == idItem);

            if (thisItem == null) return;

            thisItem.Name = NameText.Text;
            thisItem.Cost = int.Parse(CostText.Text);
            thisItem.Derscription = DerscriptionText.Text;
           
            var Item = App.DbContext.Items.FirstOrDefault(x => x.ItemId == idItem);
            if (Item == null) return ;
            {
                Item.Name = NameText.Text;
                Item.Derscription = DerscriptionText.Text;
                Item.Cost = int.Parse(CostText.Text);
            }
        }
        else
        {
            var newItem = new Item()
            {
                Name = NameText.Text,
                Derscription = DerscriptionText.Text,
                Cost = int.Parse(CostText.Text)
            };
            App.DbContext.Items.Add(newItem);

            App.DbContext.SaveChanges();
        }
        App.DbContext.SaveChanges();
        this.Close();


    }


}
