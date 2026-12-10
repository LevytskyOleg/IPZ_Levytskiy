using System.Windows;
using lab2_14.Entity;
using lab2_14.Infrastructure;
using lab2_14.Request;

namespace lab2_14;

public partial class SignUpForService : Window
{
    public BookingFormViewModel Vm { get; } = new();
    private readonly int _serviceId;

    public SignUpForService(int serviceId)
    {
        InitializeComponent();
        DataContext = Vm;
        _serviceId = serviceId;
        Vm.Date = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
        Vm.Time = "12:00";
    }

    private async void SubmitClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = Vm.Validate(out var time);
        if (Vm.ErrorText.Length > 0) return;

        Vm.IsBusy = true;
        try
        {
            await AddBookingRequest.Send(Vm.ClientName.Trim(), Vm.Phone.Trim(), time, _serviceId);
            MessageBox.Show(this, "Вас успішно записано на послугу.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "записатися на послугу", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
