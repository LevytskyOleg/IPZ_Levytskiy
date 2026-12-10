using System.Windows;
using System.Windows.Controls;
using lab4_14.Entity;
using lab4_14.Infrastructure;
using lab4_14.Request;

namespace lab4_14;

public partial class BookingsPage : Window
{
    public BookingsViewModel Vm { get; } = new();

    public BookingsPage()
    {
        InitializeComponent();
        DataContext = Vm;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            var bookings = await ListBookingsRequest.Send();
            Vm.Bookings.Clear();
            foreach (var b in bookings) Vm.Bookings.Add(b);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завантажити записи", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void EditClick(object sender, RoutedEventArgs e)
    {
        var booking = (BookingDto)((Button)sender).Tag;
        var edit = new EditBooking(booking) { Owner = this };
        edit.ShowDialog();
        _ = LoadAsync();
    }

    private async void CancelClick(object sender, RoutedEventArgs e)
    {
        var booking = (BookingDto)((Button)sender).Tag;
        if (MessageBox.Show(this, $"Скасувати запис «{booking.ServiceName}» для {booking.ClientName}?", "Підтвердження",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            await CancelBookingRequest.Send(booking.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "скасувати запис", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private async void CompleteClick(object sender, RoutedEventArgs e)
    {
        var booking = (BookingDto)((Button)sender).Tag;
        var dialog = new AwardPoints { Owner = this };
        if (dialog.ShowDialog() != true || dialog.AwardedPoints is not int points) return;

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            await CompleteBookingRequest.Send(booking.Id, points);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завершити запис", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
