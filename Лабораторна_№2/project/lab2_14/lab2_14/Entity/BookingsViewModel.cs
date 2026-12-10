using System.Collections.ObjectModel;

namespace lab2_14.Entity;

public class BookingsViewModel : BindableBase
{
    private string _errorText = "";
    private bool _isBusy;

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => Set(ref _isBusy, value);
    }

    public ObservableCollection<BookingDto> Bookings { get; } = new();
}
