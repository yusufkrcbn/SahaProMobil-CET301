namespace SahaProMobil.Pages;

public sealed class LoginPage : ContentPage
{
    public LoginPage()
    {
        Title = "Giriş";

        var username = new Entry { Placeholder = "Kullanıcı adı" };
        var password = new Entry { Placeholder = "Şifre", IsPassword = true };
        var loginButton = new Button { Text = "Giriş yap" };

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
                    new Label { Text = "SahaPro", FontSize = 32, FontAttributes = FontAttributes.Bold },
                    new Label { Text = "Yönetim paneline giriş yapın." },
                    username,
                    password,
                    loginButton
                }
            }
        };
    }
}
