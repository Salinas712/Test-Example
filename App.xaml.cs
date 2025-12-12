namespace MAUI_Test;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnStart()
    {
        base.OnStart();
        Application.Current.RequestedThemeChanged += (s, e) =>
        {
            AppTheme currentTheme = Application.Current.PlatformAppTheme;
        };
    }
}