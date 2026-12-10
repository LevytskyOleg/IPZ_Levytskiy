using System.Windows;
using lab2_14.Entity;
using lab2_14.Infrastructure;
using lab2_14.Request;

namespace lab2_14;

public partial class EditBooking : Window
{
    public BookingFormViewModel Vm { get; } = new();
    private readonly int _bookingId;

    public EditBooking(BookingDto booking)
    {
        InitializeComponent();
        DataContext = Vm;
        _bookingId = booking.Id;
        Vm.ClientName = booking.ClientName;
        Vm.Phone = booking.Phone;
        var time = DateTime.Parse(booking.Time);
        Vm.Date = time.ToString("yyyy-MM-dd");
        Vm.Time = time.ToString("HH:mm");
    }

    private async void SaveClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = Vm.Validate(out var time);
        if (Vm.ErrorText.Length > 0) return;

        Vm.IsBusy = true;
        try
        {
            await UpdateBookingRequest.Send(_bookingId, Vm.ClientName.Trim(), Vm.Phone.Trim(), time);
            Close();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "оновити запис", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
