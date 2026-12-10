using System.Windows;
using lab4_14.Entity;
using lab4_14.Infrastructure;
using lab4_14.Request;

namespace lab4_14;

public partial class Bonuses : Window
{
    public BonusesViewModel Vm { get; } = new();

    public Bonuses()
    {
        InitializeComponent();
        DataContext = Vm;
    }

    private async void CheckClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Vm.ClientName))
        {
            Vm.ErrorText = "Введіть ім'я клієнта.";
            return;
        }

        Vm.ErrorText = "";
        Vm.ResultText = "";
        Vm.IsBusy = true;
        try
        {
            var bonus = await GetBonusRequest.Send(Vm.ClientName.Trim());
            Vm.ResultText = $"Доступні бали: {bonus.Points}";
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "перевірити бали", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
