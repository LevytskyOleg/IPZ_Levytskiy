using System.Windows;
using System.Windows.Input;
using lab2_14.Entity;
using lab2_14.Infrastructure;
using lab2_14.Request;

namespace lab2_14;

public partial class MainWindow : Window
{
    public CatalogViewModel Catalog { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = Catalog;
        Loaded += async (_, _) => await SearchAsync();
    }

    private async void SearchClick(object sender, RoutedEventArgs e) => await SearchAsync();

    private async Task SearchAsync()
    {
        Catalog.ErrorText = "";
        Catalog.IsBusy = true;
        try
        {
            var services = await SearchServicesRequest.Send(Catalog.Query.Trim());
            Catalog.Services.Clear();
            foreach (var s in services) Catalog.Services.Add(s);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Catalog.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завантажити каталог послуг", this);
        }
        finally
        {
            Catalog.IsBusy = false;
        }
    }

    private void Grid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Grid.SelectedItem is not ServiceDto service) return;
        var details = new ServiceDetails(service.Id) { Owner = this };
        details.ShowDialog();
        _ = SearchAsync();
    }

    private void BookingsClick(object sender, RoutedEventArgs e)
    {
        var bookings = new BookingsPage { Owner = this };
        bookings.ShowDialog();
    }

    private void BonusesClick(object sender, RoutedEventArgs e)
    {
        var bonuses = new Bonuses { Owner = this };
        bonuses.ShowDialog();
    }
}
