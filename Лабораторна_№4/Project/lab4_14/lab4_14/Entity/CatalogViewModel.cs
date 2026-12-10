using System.Collections.ObjectModel;

namespace lab4_14.Entity;

public class CatalogViewModel : BindableBase
{
    private string _query = "";
    private string _errorText = "";
    private bool _isBusy;

    public string Query
    {
        get => _query;
        set => Set(ref _query, value);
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

    public ObservableCollection<ServiceDto> Services { get; } = new();
}
