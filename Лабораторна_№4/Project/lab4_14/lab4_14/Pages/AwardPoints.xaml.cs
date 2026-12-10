using System.Windows;
using lab4_14.Entity;

namespace lab4_14;

public partial class AwardPoints : Window
{
    public AwardPointsViewModel Vm { get; } = new();
    public int? AwardedPoints { get; private set; }

    public AwardPoints()
    {
        InitializeComponent();
        DataContext = Vm;
        Vm.Points = "10";
    }

    private void OkClick(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(Vm.Points, out var points) || points < 0)
        {
            Vm.ErrorText = "Кількість балів має бути цілим невід'ємним числом.";
            return;
        }
        AwardedPoints = points;
        DialogResult = true;
        Close();
    }

    private void CancelClick(object sender, RoutedEventArgs e) => Close();
}
