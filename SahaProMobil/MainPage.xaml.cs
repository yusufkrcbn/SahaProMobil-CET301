using SahaProMobil.Models;
using SahaProMobil.Services;

namespace SahaProMobil;

public partial class MainPage : ContentPage
{
    private int calendarRequest;
    private bool handlingSlot;

    public MainPage()
    {
        InitializeComponent();
        CalendarDate.Date = DateTime.Today;
        CalendarDate.DateSelected += async (_, _) => await RefreshSlotsAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshSlotsAsync();
    }

    private async Task RefreshSlotsAsync()
    {
        int request = ++calendarRequest;
        DateTime date = CalendarDate.Date ?? DateTime.Today;
        SlotList.IsEnabled = false;

        try
        {
            var reservations = await ReservationStore.GetDayAsync(date);
            var subscribers = await SubscriptionStore.GetAllAsync();
            if (request != calendarRequest)
                return;

            SlotList.ItemsSource = CalendarSettings.GetSlots(date)
                .Select(slot => new CalendarSlot(slot.Start, slot.End,
                    reservations.FirstOrDefault(booking =>
                        booking.Start < slot.End && booking.End > slot.Start),
                    subscribers.FirstOrDefault(item => item.Overlaps(slot.Start, slot.End))))
                .ToList();
        }
        catch (Exception)
        {
            if (request == calendarRequest)
            {
                SlotList.ItemsSource = null;
                await DisplayAlertAsync("Takvim yüklenemedi", "Lütfen tekrar deneyin.", "Tamam");
            }
        }
        finally
        {
            if (request == calendarRequest)
                SlotList.IsEnabled = true;
        }
    }

    private async void OnSlotClicked(object? sender, EventArgs e)
    {
        if (handlingSlot || sender is not Button { CommandParameter: CalendarSlot slot })
            return;

        handlingSlot = true;
        try
        {
            if (slot.Booking is { } booking)
            {
                bool delete = await DisplayAlertAsync(
                    "Rezervasyon",
                    $"{booking.Start:dd.MM.yyyy HH:mm} – {booking.End:HH:mm}\n" +
                    $"{booking.CustomerName}\n{booking.Phone}\n\nRezervasyon silinsin mi?",
                    "Sil", "Kapat");

                if (delete)
                    await ReservationStore.DeleteAsync(booking);
            }
            else if (slot.Subscriber is { } subscriber)
            {
                await DisplayAlertAsync("Haftalık abonelik",
                    $"{subscriber.Name}\n{subscriber.Phone}\n{subscriber.Schedule}", "Tamam");
            }
            else
            {
                string? name = await DisplayPromptAsync("Yeni rezervasyon", "Müşteri adı ve soyadı");
                if (name is null)
                    return;

                if (string.IsNullOrWhiteSpace(name))
                {
                    await DisplayAlertAsync("Eksik bilgi", "Müşteri adını girin.", "Tamam");
                    return;
                }

                string? phone = await DisplayPromptAsync(
                    "Telefon", "Müşteri telefon numarası", keyboard: Keyboard.Telephone);
                if (phone is null)
                    return;

                if (!phone.Any(char.IsDigit) ||
                    phone.Any(character => !char.IsDigit(character) && !" +()-".Contains(character)))
                {
                    await DisplayAlertAsync("Geçersiz telefon", "Telefon numarasını kontrol edin.", "Tamam");
                    return;
                }

                bool added = await ReservationStore.TryAddAsync(new Reservation
                {
                    Start = slot.Start,
                    End = slot.End,
                    CustomerName = name.Trim(),
                    Phone = phone.Trim()
                });

                if (!added)
                    await DisplayAlertAsync("Saat dolu", "Bu seans başka bir rezervasyonla çakışıyor.", "Tamam");
            }

            await RefreshSlotsAsync();
        }
        catch (Exception)
        {
            await DisplayAlertAsync("İşlem yapılamadı", "Rezervasyon işlemini tekrar deneyin.", "Tamam");
        }
        finally
        {
            handlingSlot = false;
        }
    }
}
