using System.Windows;
using lab4_14.Entity;
using lab4_14.Infrastructure;
using lab4_14.Request;

namespace lab4_14;

public partial class ServiceDetails : Window
{
    public ServiceDetailsViewModel Vm { get; } = new();
    private readonly int _serviceId;

    public ServiceDetails(int serviceId)
    {
        InitializeComponent();
        DataContext = Vm;
        _serviceId = serviceId;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Vm.IsBusy = true;
        try
        {
            Vm.Load(await ServiceDetailsRequest.Send(_serviceId));
            var reviews = await GetReviewsRequest.Send(_serviceId);
            Vm.Reviews.Clear();
            foreach (var r in reviews) Vm.Reviews.Add(r);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завантажити інформацію про послугу", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void SignUpClick(object sender, RoutedEventArgs e)
    {
        var signUp = new SignUpForService(_serviceId) { Owner = this };
        signUp.ShowDialog();
    }

    private async void RateClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            Vm.Load(await RateServiceRequest.Send(_serviceId, Vm.ReviewRating));
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "оцінити послугу", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private async void AddReviewClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Vm.ReviewerName) || string.IsNullOrWhiteSpace(Vm.ReviewText))
        {
            Vm.ErrorText = "Введіть ім'я та текст відгуку.";
            return;
        }

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            await AddReviewRequest.Send(_serviceId, Vm.ReviewerName.Trim(), Vm.ReviewText.Trim(), Vm.ReviewRating);
            var reviews = await GetReviewsRequest.Send(_serviceId);
            Vm.Reviews.Clear();
            foreach (var r in reviews) Vm.Reviews.Add(r);
            Vm.ReviewText = "";
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "додати відгук", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
