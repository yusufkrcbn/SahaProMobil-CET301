using System.Collections.ObjectModel;
using System.Globalization;
using SahaProMobil.Models;
using SahaProMobil.Services;

namespace SahaProMobil.Pages;

public sealed class SubscriptionsPage : ContentPage
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private readonly ObservableCollection<Subscription> visibleSubscriptions = new();
    private readonly SearchBar search = new() { Placeholder = "Ad veya telefon ara" };
    private readonly Label emptyMessage = new();
    private List<Subscription> subscriptions = new();
    private bool loading;
    private bool editing;

    public SubscriptionsPage()
    {
        Title = "Aboneler";
        SetDynamicResource(BackgroundColorProperty, "SahaBackground");

        var heading = new Label { Text = Title };
        heading.SetDynamicResource(VisualElement.StyleProperty, "SahaHeadingStyle");

        search.SetDynamicResource(SearchBar.TextColorProperty, "SahaText");
        search.SetDynamicResource(SearchBar.PlaceholderColorProperty, "SahaText");
        search.SetDynamicResource(VisualElement.BackgroundColorProperty, "SahaSurface");
        search.TextChanged += (_, _) => ApplySearch();

        emptyMessage.Margin = new Thickness(0, 12);
        emptyMessage.SetDynamicResource(Label.TextColorProperty, "SahaText");

        var list = new CollectionView
        {
            ItemsSource = visibleSubscriptions,
            EmptyView = emptyMessage,
            ItemTemplate = new DataTemplate(CreateCard)
        };

        var add = new Button { Text = "Yeni abone ekle" };
        add.SetDynamicResource(VisualElement.StyleProperty, "SahaPrimaryButton");
        add.Clicked += async (_, _) => await EditAsync(null);

        var header = new VerticalStackLayout
        {
            Spacing = 12,
            Children = { heading, add, search }
        };

        var layout = new Grid
        {
            Padding = 24,
            RowSpacing = 16,
            RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Star }
            }
        };

        layout.Children.Add(header);
        Grid.SetRow(list, 1);
        layout.Children.Add(list);
        Content = layout;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (loading)
            return;

        loading = true;
        try
        {
            subscriptions = await SubscriptionStore.GetAllAsync();
            ApplySearch();
        }
        catch (Exception)
        {
            emptyMessage.Text = "Aboneler yüklenemedi.";
        }
        finally
        {
            loading = false;
        }
    }

    private void ApplySearch()
    {
        string query = search.Text?.Trim() ?? "";
        var matches = subscriptions
            .Where(item => query.Length == 0 ||
                Turkish.CompareInfo.IndexOf(item.Name, query, CompareOptions.IgnoreCase) >= 0 ||
                item.Phone.Contains(query, StringComparison.Ordinal))
            .OrderBy(item => item.Name, StringComparer.Create(Turkish, true));

        emptyMessage.Text = subscriptions.Count == 0
            ? "Henüz abone kaydı yok."
            : "Aramana uygun abone bulunamadı.";

        visibleSubscriptions.Clear();
        foreach (var subscription in matches)
            visibleSubscriptions.Add(subscription);
    }

    private async Task EditAsync(Subscription? existing)
    {
        if (editing)
            return;

        editing = true;
        try
        {
            string title = existing is null ? "Yeni abone" : "Aboneyi düzenle";
            var name = await DisplayPromptAsync(title, "Abone adı",
                "İleri", "Vazgeç", initialValue: existing?.Name ?? "", maxLength: 100);
            if (name is null)
                return;

            if (string.IsNullOrWhiteSpace(name))
            {
                await DisplayAlertAsync("Eksik bilgi", "Abone adını girin.", "Tamam");
                return;
            }

            var phone = await DisplayPromptAsync(title, "Telefon numarası",
                "Kaydet", "Vazgeç", initialValue: existing?.Phone ?? "",
                maxLength: 30, keyboard: Keyboard.Telephone);
            if (phone is null)
                return;

            if (!phone.Any(char.IsDigit) ||
                phone.Any(character => !char.IsDigit(character) && !" +()-".Contains(character)))
            {
                await DisplayAlertAsync("Geçersiz telefon", "Telefon numarasını kontrol edin.", "Tamam");
                return;
            }

            DayOfWeek[] weekdays =
            [
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
            ];

            var dayLabels = weekdays.Select(Turkish.DateTimeFormat.GetDayName).ToArray();
            string? chosenDay = await DisplayActionSheetAsync("Haftalık gün", "Vazgeç", null, dayLabels);
            int dayIndex = Array.IndexOf(dayLabels, chosenDay);
            if (dayIndex < 0)
                return;

            var slots = CalendarSettings.GetSlots(DateTime.Today).ToList();
            var timeLabels = slots.Select(slot => $"{slot.Start:HH:mm} – {slot.End:HH:mm}").ToArray();
            string? chosenTime = await DisplayActionSheetAsync("Haftalık seans", "Vazgeç", null, timeLabels);
            int slotIndex = Array.IndexOf(timeLabels, chosenTime);
            if (slotIndex < 0)
                return;

            var slot = slots[slotIndex];
            bool saved = await SubscriptionStore.TrySaveAsync(new Subscription
            {
                Id = existing?.Id ?? 0,
                Name = name.Trim(),
                Phone = phone.Trim(),
                Weekday = (int)weekdays[dayIndex],
                StartMinute = (int)slot.Start.TimeOfDay.TotalMinutes,
                DurationMinutes = (int)(slot.End - slot.Start).TotalMinutes
            });

            if (!saved)
            {
                await DisplayAlertAsync("Saat dolu",
                    "Bu haftalık seans başka bir abonelik veya rezervasyonla çakışıyor.",
                    "Tamam");
                return;
            }

            if (existing is null)
                search.Text = "";

            await RefreshAsync();
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Kayıt başarısız", "Abone kaydedilemedi.", "Tamam");
        }
        finally
        {
            editing = false;
        }
    }

    private async Task DeleteAsync(Subscription item)
    {
        if (editing)
            return;

        editing = true;
        try
        {
            if (!await DisplayAlertAsync(
                "Aboneyi sil", $"{item.Name} silinsin mi?", "Sil", "Vazgeç"))
                return;

            await SubscriptionStore.DeleteAsync(item);
            await RefreshAsync();
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Silinemedi", "Abone silinemedi.", "Tamam");
        }
        finally
        {
            editing = false;
        }
    }

    private Border CreateCard()
    {
        var name = new Label { FontAttributes = FontAttributes.Bold };
        var phone = new Label();
        var schedule = new Label();
        schedule.SetBinding(Label.TextProperty, nameof(Subscription.Schedule));
        schedule.SetDynamicResource(Label.TextColorProperty, "SahaText");
        name.SetBinding(Label.TextProperty, nameof(Subscription.Name));
        phone.SetBinding(Label.TextProperty, nameof(Subscription.Phone));
        name.SetDynamicResource(Label.TextColorProperty, "SahaText");
        phone.SetDynamicResource(Label.TextColorProperty, "SahaText");

        var edit = new Button { Text = "Düzenle" };
        var delete = new Button { Text = "Sil" };
        edit.SetDynamicResource(VisualElement.StyleProperty, "SahaPrimaryButton");
        delete.SetDynamicResource(VisualElement.StyleProperty, "SahaPrimaryButton");

        var card = new Border
        {
            Margin = new Thickness(0, 0, 0, 8),
            Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    name,
                    phone,
                    schedule,
                    new HorizontalStackLayout { Spacing = 8, Children = { edit, delete } }
                }
            }
        };

        edit.Clicked += async (_, _) =>
        {
            if (card.BindingContext is Subscription item)
                await EditAsync(item);
        };
        delete.Clicked += async (_, _) =>
        {
            if (card.BindingContext is Subscription item)
                await DeleteAsync(item);
        };
        card.SetDynamicResource(VisualElement.StyleProperty, "SahaCardStyle");
        return card;
    }
}
