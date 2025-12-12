using MAUI_Test.ViewModels;

namespace MAUI_Test;

public partial class MainPage : ContentPage
{
    int count = 0;

    private MainViewModel _model;
    public MainPage(MainViewModel mainViewModel)
    {
        InitializeComponent();
        _model = mainViewModel;
        BindingContext = mainViewModel;
    }

    protected override void OnAppearing() // UI
    {
        base.OnAppearing();
         _model.GetApiData();
    }

    private void ChangeValueSwitch(Object sender, EventArgs e)
    {
        if (SwitchDarkMode.IsToggled)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
    }
}