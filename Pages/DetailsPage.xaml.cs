using MAUI_Test.ViewModels;

namespace MAUI_Test.Pages;

public partial class DetailsPage : ContentPage
{
    public DetailsPage(DetailsViewModel detailsViewModel)
    {
        InitializeComponent();
        BindingContext = detailsViewModel;
    }
}