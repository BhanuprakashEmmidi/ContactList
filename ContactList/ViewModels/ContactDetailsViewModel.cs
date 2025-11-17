using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Models;


namespace ContactList.ViewModels;

public partial class ContactDetailsViewModel : ObservableObject
{
    [ObservableProperty] private string name;
    [ObservableProperty] private string email;
    [ObservableProperty] private string phoneNumber;
    [ObservableProperty] private string description;

    private readonly INavigation navigation;

    public ContactDetailsViewModel(PersonContact contact, INavigation navigation)
    {
        Name = contact.Name;
        Email = contact.Email;
        PhoneNumber = contact.PhoneNumber;
        Description = contact.Description;

        this.navigation = navigation;
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await navigation.PopAsync();
    }
}
