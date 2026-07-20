using ContactListApp.ViewModels;
using ContactListApp.Views;

namespace ContactListApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();


        builder.Services.AddSingleton<ContactViewModel>();

        builder.Services.AddSingleton<AddContactPage>();
        builder.Services.AddSingleton<ContactsPage>();
        builder.Services.AddSingleton<ContactDetailsPage>();


        return builder.Build();
    }
}