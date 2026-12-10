using System.Globalization;

namespace lab4_14.Entity;

public class BookingFormViewModel : BindableBase
{
    private string _clientName = "";
    private string _phone = "";
    private string _date = "";
    private string _time = "";
    private string _errorText = "";
    private bool _isBusy;

    public string ClientName
    {
        get => _clientName;
        set => Set(ref _clientName, value);
    }

    public string Phone
    {
        get => _phone;
        set => Set(ref _phone, value);
    }

    public string Date
    {
        get => _date;
        set => Set(ref _date, value);
    }

    public string Time
    {
        get => _time;
        set => Set(ref _time, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (Set(ref _isBusy, value)) OnPropertyChanged(nameof(IsIdle));
        }
    }

    public bool IsIdle => !IsBusy;

    /// <summary>Ті самі перевірки, що й на сервері – помилка видна одразу, без зайвого запиту.</summary>
    public string Validate(out DateTime time)
    {
        time = default;
        if (ClientName.Trim().Length < 3) return "Ім'я клієнта має містити щонайменше 3 символи.";
        if (!System.Text.RegularExpressions.Regex.IsMatch(Phone.Trim(), @"^\+?\d{10,15}$")) return "Некоректний номер телефону.";
        if (!DateTime.TryParse($"{Date.Trim()} {Time.Trim()}", CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
            return "Введіть коректні дату й час (напр. 2026-10-01 14:30).";
        if (time <= DateTime.Now) return "Час запису має бути в майбутньому.";
        return "";
    }
}
