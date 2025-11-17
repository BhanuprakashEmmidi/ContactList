using System.Collections.ObjectModel;
using ContactList.Models;

namespace ContactList;

public partial class App : Application
{
    public static ObservableCollection<PersonContact> Contacts { get; } = new();

    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new Views.AddContactPage());
    }
}
