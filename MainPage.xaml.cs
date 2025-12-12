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

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        // count++;
        //
        // if (count == 1)
        //     CounterBtn.Text = $"Clicked {count} time";
        // else
        //     CounterBtn.Text = $"Clicked {count} times";
        //
        // SemanticScreenReader.Announce(CounterBtn.Text);
    }


    protected override void OnAppearing() // UI
    {
        base.OnAppearing();
         _model.GetApiData();
    }
}