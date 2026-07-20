using ContactListApp.ViewModels;

namespace ContactListApp.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage(ContactViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
    }
}