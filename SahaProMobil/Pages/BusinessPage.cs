namespace SahaProMobil.Pages;

public sealed class BusinessPage : ContentPage
{
    public BusinessPage()
    {
        Title = "Saha Detayları";
        SetDynamicResource(BackgroundColorProperty, "SahaBackground");
        var heading = new Label { Text = Title };
        heading.SetDynamicResource(VisualElement.StyleProperty, "SahaHeadingStyle");
        var card = new Border { Margin = 24, Content = heading };
        card.SetDynamicResource(VisualElement.StyleProperty, "SahaCardStyle");
        Content = card;
    }
}
