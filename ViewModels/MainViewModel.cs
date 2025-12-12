using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MAUI_Test.Models;
using MAUI_Test.Pages;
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

    [RelayCommand]
    public async Task NavigateDetails(User user)
    {
        await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>()
        {
            { nameof(User), user }
        });
    }

    public async Task GetApiData()
    {
        if (items.Count == 0)
        {
            var result = await _connection.GetAllData();
            items.Clear();
            result.ToList().ForEach(user=> items.Add(user));
        }
    }
}