using System.Collections.ObjectModel;

namespace lab2_14.Entity;

public class ServiceDetailsViewModel : BindableBase
{
    private string _name = "";
    private string _category = "";
    private string _price = "";
    private string _description = "";
    private string _rating = "";
    private string _reviewerName = "";
    private string _reviewText = "";
    private int _reviewRating = 5;
    private string _errorText = "";
    private bool _isBusy;

    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    public string Category
    {
        get => _category;
        set => Set(ref _category, value);
    }

    public string Price
    {
        get => _price;
        set => Set(ref _price, value);
    }

    public string Description
    {
        get => _description;
        set => Set(ref _description, value);
    }

    public string Rating
    {
        get => _rating;
        set => Set(ref _rating, value);
    }

    public string ReviewerName
    {
        get => _reviewerName;
        set => Set(ref _reviewerName, value);
    }

    public string ReviewText
    {
        get => _reviewText;
        set => Set(ref _reviewText, value);
    }

    public int ReviewRating
    {
        get => _reviewRating;
        set => Set(ref _reviewRating, value);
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

    public int[] RatingOptions { get; } = { 1, 2, 3, 4, 5 };

    public ObservableCollection<ReviewDto> Reviews { get; } = new();

    public void Load(ServiceDto s)
    {
        Name = s.Name;
        Category = s.Category;
        Price = $"{s.Price:0} грн";
        Description = s.Description;
        Rating = s.RatingCount == 0 ? "Ще немає оцінок" : $"{s.AverageRating:0.0} ★ ({s.RatingCount} оцінок)";
    }
}
