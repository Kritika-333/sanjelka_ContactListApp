using CommunityToolkit.Mvvm.ComponentModel;

namespace ContactListApp.Models;

public partial class ContactModel : ObservableObject
{
    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string phoneNumber = "";

    [ObservableProperty]
    private string description = "";
}