namespace SahaProMobil;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
	}

    private void OnLogoutClicked(object? sender, EventArgs e)
    {
        if (Window is { } window)
            window.Page = new global::SahaProMobil.Pages.LoginPage();
    }
}
