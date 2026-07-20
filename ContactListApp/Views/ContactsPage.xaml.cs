using ContactListApp.Models;
using ContactListApp.ViewModels;

namespace ContactListApp.Views;

public partial class ContactsPage : ContentPage
{

    private readonly ContactViewModel viewModel;


    public ContactsPage(ContactViewModel vm)
    {
        InitializeComponent();

        viewModel = vm;

        BindingContext = vm;
    }



    private bool isNavigating = false;

    private async void Contacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isNavigating)
            return;

        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var contact = e.CurrentSelection[0] as ContactModel;

        if (contact == null)
            return;

        isNavigating = true;

        ContactsCollection.SelectedItem = null;

        await viewModel.OpenDetailsCommand.ExecuteAsync(contact);

        isNavigating = false;
    }



    private async void AddContact_Clicked(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync("//AddContactPage");

    }

}