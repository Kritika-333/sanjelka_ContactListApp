using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactListApp.Models;
using ContactListApp.Views;
using System.Collections.ObjectModel;

namespace ContactListApp.ViewModels;

public partial class ContactViewModel : ObservableObject
{

    public ObservableCollection<ContactModel> Contacts { get; } = new();


    [ObservableProperty]
    private string name = "";


    [ObservableProperty]
    private string email = "";


    [ObservableProperty]
    private string phoneNumber = "";


    [ObservableProperty]
    private string description = "";


    [ObservableProperty]
    private ContactModel? selectedContact;



    [RelayCommand]
    public async Task Save()
    {
        Contacts.Add(new ContactModel
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        });

        Name = "";
        Email = "";
        PhoneNumber = "";
        Description = "";

        await Shell.Current.GoToAsync(nameof(ContactsPage), true);
    }



    [RelayCommand]
    public async Task OpenDetails(ContactModel contact)
    {
        if (contact == null)
            return;

        SelectedContact = contact;

        await Shell.Current.GoToAsync(nameof(ContactDetailsPage), true);
    }



    [RelayCommand]
    public async Task UpdateContact()
    {

        OnPropertyChanged(nameof(Contacts));


        await Shell.Current.GoToAsync("..");

    }


}