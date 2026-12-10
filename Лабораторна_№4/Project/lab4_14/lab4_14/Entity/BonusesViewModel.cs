namespace lab4_14.Entity;

public class BonusesViewModel : BindableBase
{
    private string _clientName = "";
    private string _resultText = "";
    private string _errorText = "";
    private bool _isBusy;

    public string ClientName
    {
        get => _clientName;
        set => Set(ref _clientName, value);
    }

    public string ResultText
    {
        get => _resultText;
        set => Set(ref _resultText, value);
    }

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
}
