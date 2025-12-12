using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MAUI_Test.Models;
using MAUI_Test.Services;

namespace MAUI_Test.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private APiConnection _connection;

    public MainViewModel(APiConnection apiConnection)
    {
        _connection = apiConnection;
        Items = new ObservableCollection<User>();
    }

    [ObservableProperty] 
    ObservableCollection<User> items;

    public async Task GetApiData()
    {
        Console.WriteLine("Here the Api");
        var result = await _connection.GetAllData();
        result.ForEach(x=> items.Add(x));
    }
    
}