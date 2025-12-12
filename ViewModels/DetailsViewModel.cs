using CommunityToolkit.Mvvm.ComponentModel;
using MAUI_Test.Models;

namespace MAUI_Test.ViewModels;

[QueryProperty(nameof(User), nameof(User))]
public partial class DetailsViewModel : ObservableObject
{
    [ObservableProperty] 
    public User user;
}