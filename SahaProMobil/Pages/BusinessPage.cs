namespace SahaProMobil.Pages;

public sealed class BusinessPage : ContentPage
{
    private readonly Image photo = new()
    {
        Aspect = Aspect.AspectFill,
        HeightRequest = 200,
        IsVisible = false
    };

    private readonly Entry name = new() { Placeholder = "Örn. SahaPro Halısaha" };
    private readonly Entry address = new() { Placeholder = "Mahalle, cadde ve kapı numarası" };
    private readonly Entry contact = new() { Placeholder = "Ad soyad" };
    private readonly Entry phone = new() { Placeholder = "Telefon numarası", Keyboard = Keyboard.Telephone };
    private readonly Editor services = new()
    {
        Placeholder = "Örn. Otopark, duş, soyunma odası",
        AutoSize = EditorAutoSizeOption.TextChanges
    };

    public BusinessPage()
    {
        Title = "Saha Detayları";
        SetDynamicResource(BackgroundColorProperty, "SahaBackground");

        var heading = new Label { Text = Title };
        heading.SetDynamicResource(VisualElement.StyleProperty, "SahaHeadingStyle");

        var pickPhoto = new Button { Text = "Saha fotoğrafı seç" };
        pickPhoto.SetDynamicResource(VisualElement.StyleProperty, "SahaPrimaryButton");
        pickPhoto.Clicked += PickPhotoAsync;

        var form = new VerticalStackLayout
        {
            Spacing = 10,
            Children =
            {
                photo,
                pickPhoto,
                new Label { Text = "Saha adı" },
                name,
                new Label { Text = "Adres" },
                address,
                new Label { Text = "İlgili kişi" },
                contact,
                new Label { Text = "Telefon" },
                phone,
                new Label { Text = "Hizmetler" },
                services
            }
        };

        var card = new Border { Content = form };
        card.SetDynamicResource(VisualElement.StyleProperty, "SahaCardStyle");

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 24,
                Spacing = 16,
                MaximumWidthRequest = 700,
                Children = { heading, card }
            }
        };
    }

    private async void PickPhotoAsync(object? sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        button.IsEnabled = false;

        try
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Saha fotoğrafı seç",
                FileTypes = FilePickerFileType.Images
            });

            if (file is null)
                return;

            using var input = await file.OpenReadAsync();
            using var buffer = new MemoryStream();
            await input.CopyToAsync(buffer);
            byte[] imageBytes = buffer.ToArray();

            photo.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
            photo.IsVisible = true;
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Fotoğraf açılamadı", "Başka bir fotoğraf seçip tekrar dene.", "Tamam");
        }
        finally
        {
            button.IsEnabled = true;
        }
    }
}
