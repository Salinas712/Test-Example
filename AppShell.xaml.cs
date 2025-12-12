using MAUI_Test.Pages;

namespace MAUI_Test;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(DetailsPage),typeof(DetailsPage));
    }
}