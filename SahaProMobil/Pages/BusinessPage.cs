using SahaProMobil.Models;
using SahaProMobil.Services;

namespace SahaProMobil.Pages;

public sealed class BusinessPage : ContentPage
{
    private bool loaded;
    private readonly Button save = new() { Text = "Kaydet" };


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

        foreach (var field in new[] { name, address, contact, phone })
        {
            field.SetDynamicResource(Entry.TextColorProperty, "SahaText");
            field.SetDynamicResource(Entry.PlaceholderColorProperty, "SahaText");
            field.SetDynamicResource(VisualElement.BackgroundColorProperty, "SahaSurface");
        }

        services.SetDynamicResource(Editor.TextColorProperty, "SahaText");
        services.SetDynamicResource(Editor.PlaceholderColorProperty, "SahaText");
        services.SetDynamicResource(VisualElement.BackgroundColorProperty, "SahaSurface");

        var heading = new Label { Text = Title };
        heading.SetDynamicResource(VisualElement.StyleProperty, "SahaHeadingStyle");

        save.SetDynamicResource(VisualElement.StyleProperty, "SahaPrimaryButton");
        save.Clicked += SaveAsync;

        var form = new VerticalStackLayout
        {
            Spacing = 10,
            Children =
            {
                new Label { Text = "Saha adı" },
                name,
                new Label { Text = "Adres" },
                address,
                new Label { Text = "İlgili kişi" },
                contact,
                new Label { Text = "Telefon" },
                phone,
                new Label { Text = "Hizmetler" },
                services,
                save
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

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (loaded)
            return;

        Content.IsEnabled = false;
        try
        {
            var business = await BusinessStore.LoadAsync();
            if (business is not null)
            {
                name.Text = business.Name;
                address.Text = business.Address;
                contact.Text = business.Contact;
                phone.Text = business.Phone;
                services.Text = business.Services;
            }
            loaded = true;
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Kayıt açılamadı", "Saha bilgileri yüklenemedi.", "Tamam");
        }
        finally
        {
            Content.IsEnabled = true;
        }
    }

    private async void SaveAsync(object? sender, EventArgs e)
    {
        if (!loaded)
            return;

        if (string.IsNullOrWhiteSpace(name.Text))
        {
            await DisplayAlertAsync("Eksik bilgi", "Saha adını gir.", "Tamam");
            return;
        }

        save.IsEnabled = false;
        try
        {
            await BusinessStore.SaveAsync(new BusinessInfo
            {
                Name = name.Text.Trim(),
                Address = address.Text?.Trim() ?? "",
                Contact = contact.Text?.Trim() ?? "",
                Phone = phone.Text?.Trim() ?? "",
                Services = services.Text?.Trim() ?? ""
            });
            await DisplayAlertAsync("Kaydedildi", "Saha bilgileri kaydedildi.", "Tamam");
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Kayıt başarısız", "Saha bilgileri kaydedilemedi.", "Tamam");
        }
        finally
        {
            save.IsEnabled = true;
        }
    }

}
