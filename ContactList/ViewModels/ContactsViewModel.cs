using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Models;
using System.Collections.ObjectModel;

namespace ContactList.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    public ObservableCollection<PersonContact> Contacts { get; }

    [ObservableProperty] private PersonContact selectedContact;
    private readonly INavigation navigation;

    public ContactsViewModel(ObservableCollection<PersonContact> contacts, INavigation navigation)
    {
        Contacts = contacts;
        this.navigation = navigation;
    }

    [RelayCommand]
    private async Task SelectContactAsync()
    {
        if (SelectedContact == null) return;

        await navigation.PushAsync(new Views.ContactDetailsPage(SelectedContact));
        SelectedContact = null;
    }

    [RelayCommand]
    private async Task AddNewContactAsync()
    {
        await navigation.PushAsync(new Views.AddContactPage());
    }
}

