using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ContactList.ViewModels;

public partial class AddContactViewModel : ObservableObject
{
    [ObservableProperty] private string name;
    [ObservableProperty] private string email;
    [ObservableProperty] private string phoneNumber;
    [ObservableProperty] private string description;

    private readonly ObservableCollection<PersonContact> contacts;
    private readonly INavigation navigation;

    public AddContactViewModel(ObservableCollection<PersonContact> contacts, INavigation navigation)
    {
        this.contacts = contacts;
        this.navigation = navigation;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Name and Email are required", "OK");
            return;
        }

        contacts.Add(new PersonContact
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        });

        
        Name = Email = PhoneNumber = Description = "";

        await navigation.PushAsync(new Views.ContactsPage());
    }
}
