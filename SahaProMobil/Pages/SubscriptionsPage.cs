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

        var header = new VerticalStackLayout
        {
            Spacing = 12,
            Children = { heading, search }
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

    private static Border CreateCard()
    {
        var name = new Label { FontAttributes = FontAttributes.Bold };
        var phone = new Label();
        name.SetBinding(Label.TextProperty, nameof(Subscription.Name));
        phone.SetBinding(Label.TextProperty, nameof(Subscription.Phone));
        name.SetDynamicResource(Label.TextColorProperty, "SahaText");
        phone.SetDynamicResource(Label.TextColorProperty, "SahaText");

        var card = new Border
        {
            Margin = new Thickness(0, 0, 0, 8),
            Content = new VerticalStackLayout { Spacing = 4, Children = { name, phone } }
        };
        card.SetDynamicResource(VisualElement.StyleProperty, "SahaCardStyle");
        return card;
    }
}
