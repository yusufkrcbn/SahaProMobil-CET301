using SahaProMobil.Models;

namespace SahaProMobil;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        CalendarDate.Date = DateTime.Today;
        CalendarDate.DateSelected += (_, _) => RefreshSlots();
        RefreshSlots();
    }

    private void RefreshSlots()
    {
        DateTime date = CalendarDate.Date ?? DateTime.Today;
        SlotList.ItemsSource = CalendarSettings.GetSlots(date)
            .Select(slot => $"{slot.Start:HH:mm} – {slot.End:HH:mm}")
            .ToList();
    }
}
