namespace SahaProMobil.Pages;

public sealed class LoginPage : ContentPage
{
    public LoginPage()
    {
        Title = "Giriş";
        SetDynamicResource(BackgroundColorProperty, "SahaBackground");
        var heading = new Label { Text = "SahaPro" };
        heading.SetDynamicResource(VisualElement.StyleProperty, "SahaHeadingStyle");

        var username = new Entry { Placeholder = "Kullanıcı adı" };
        var password = new Entry { Placeholder = "Şifre", IsPassword = true };
        foreach (var field in new[] { username, password })
        {
            field.SetDynamicResource(Entry.TextColorProperty, "SahaText");
            field.SetDynamicResource(Entry.PlaceholderColorProperty, "SahaText");
            field.SetDynamicResource(VisualElement.BackgroundColorProperty, "SahaSurface");
        }
        var loginButton = new Button { Text = "Giriş yap" };
        loginButton.SetDynamicResource(VisualElement.StyleProperty, "SahaPrimaryButton");

        loginButton.Clicked += async (_, _) =>
        {
            if (username.Text?.Trim() != "admin" || password.Text != "SahaPro123")
            {
                await DisplayAlertAsync("Giriş başarısız", "Kullanıcı adı veya şifre yanlış.", "Tamam");
                password.Text = string.Empty;
                return;
            }

            Window.Page = new AppShell();
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 24,
                Spacing = 16,
                MaximumWidthRequest = 420,
                Children =
                {
                    heading,
                    new Label { Text = "Yönetim paneline giriş yapın." },
                    username,
                    password,
                    loginButton
                }
            }
        };
    }
}
