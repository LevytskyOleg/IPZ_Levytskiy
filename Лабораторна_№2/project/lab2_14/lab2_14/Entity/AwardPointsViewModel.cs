namespace lab2_14.Entity;

public class AwardPointsViewModel : BindableBase
{
    private string _points = "";
    private string _errorText = "";

    public string Points
    {
        get => _points;
        set => Set(ref _points, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }
}
