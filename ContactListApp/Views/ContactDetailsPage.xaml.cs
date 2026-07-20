using ContactListApp.ViewModels;

namespace ContactListApp.Views;

public partial class ContactDetailsPage : ContentPage
{

    public ContactDetailsPage(ContactViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
    }



    private async void Back_Clicked(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync("..");

    }

}