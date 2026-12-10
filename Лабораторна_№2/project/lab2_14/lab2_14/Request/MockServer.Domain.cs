using System.Text.RegularExpressions;
using lab2_14.Entity;
using lab2_14.Infrastructure;

namespace lab2_14.Request;

public static partial class MockServer
{
    private static readonly Regex PhoneRegex = new(@"^\+?\d{10,15}$");

    private class MockService
    {
        public int Id;
        public string Name = "";
        public string Category = "";
        public decimal Price;
        public string Description = "";
        public decimal AverageRating;
        public int RatingCount;
    }

    private class MockBooking
    {
        public int Id;
        public string ClientName = "";
        public string Phone = "";
        public DateTime Time;
        public int ServiceId;
        public bool Completed;
    }

    private class MockReview
    {
        public int Id;
        public int ServiceId;
        public string ReviewerName = "";
        public string Text = "";
        public int Rating;
        public DateTime CreatedAt;
    }

    private class MockBonus
    {
        public string ClientName = "";
        public int Points;
    }

    private static readonly List<MockService> Services = new();
    private static readonly List<MockBooking> Bookings = new();
    private static readonly List<MockReview> Reviews = new();
    private static readonly List<MockBonus> Bonuses = new();

    static partial void InitDomain()
    {
        var id = 1;
        foreach (var (name, category, price, description) in MockData.Services)
            Services.Add(new MockService { Id = id++, Name = name, Category = category, Price = price, Description = description });
    }

    public static List<ServiceDto> SearchServices(string query)
    {
        var q = query.Trim();
        var list = q.Length == 0
            ? Services
            : Services.Where(s => s.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || s.Category.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        return list.OrderBy(s => s.Name).Select(ToDto).ToList();
    }

    public static ServiceDto ServiceDetails(int id) => ToDto(FindService(id));

    public static ServiceDto RateService(int id, int rating)
    {
        if (rating < 1 || rating > 5) throw new ApiException("VALIDATION", "Оцінка має бути від 1 до 5.");
        var s = FindService(id);
        var total = s.AverageRating * s.RatingCount + rating;
        s.RatingCount += 1;
        s.AverageRating = Math.Round(total / s.RatingCount, 2);
        return ToDto(s);
    }

    public static BookingDto AddBooking(string clientName, string phone, DateTime time, int serviceId)
    {
        ValidateBooking(clientName, phone, time);
        var service = FindService(serviceId);
        var b = new MockBooking { Id = Bookings.Count == 0 ? 1 : Bookings.Max(x => x.Id) + 1, ClientName = clientName, Phone = phone, Time = time, ServiceId = serviceId };
        Bookings.Add(b);
        return ToDto(b, service.Name);
    }

    public static BookingDto UpdateBooking(int id, string clientName, string phone, DateTime time)
    {
        ValidateBooking(clientName, phone, time);
        var b = FindBooking(id);
        b.ClientName = clientName;
        b.Phone = phone;
        b.Time = time;
        return ToDto(b, FindService(b.ServiceId).Name);
    }

    public static void CancelBooking(int id)
    {
        var b = FindBooking(id);
        Bookings.Remove(b);
    }

    public static int CompleteBooking(int id, int points)
    {
        if (points < 0) throw new ApiException("VALIDATION", "Кількість балів не може бути від'ємною.");
        var b = FindBooking(id);
        if (b.Completed) throw new ApiException("CONFLICT", "Запис уже завершено.");
        b.Completed = true;
        return AddPoints(b.ClientName, points);
    }

    public static List<BookingDto> ListBookings() =>
        Bookings.OrderBy(b => b.Time).Select(b => ToDto(b, FindService(b.ServiceId).Name)).ToList();

    public static ReviewDto AddReview(int serviceId, string reviewerName, string text, int rating)
    {
        if (rating < 1 || rating > 5) throw new ApiException("VALIDATION", "Оцінка має бути від 1 до 5.");
        FindService(serviceId);
        var r = new MockReview
        {
            Id = Reviews.Count == 0 ? 1 : Reviews.Max(x => x.Id) + 1,
            ServiceId = serviceId, ReviewerName = reviewerName, Text = text, Rating = rating, CreatedAt = DateTime.Now
        };
        Reviews.Add(r);
        return ToDto(r);
    }

    public static List<ReviewDto> GetReviews(int serviceId) =>
        Reviews.Where(r => r.ServiceId == serviceId).OrderByDescending(r => r.CreatedAt).Select(ToDto).ToList();

    public static BonusDto GetBonus(string clientName)
    {
        var b = Bonuses.FirstOrDefault(x => x.ClientName == clientName)
                ?? throw new ApiException("USER_NOT_FOUND", "Клієнта з таким ім'ям не знайдено в бонусній програмі.");
        return new BonusDto { ClientName = b.ClientName, Points = b.Points };
    }

    private static int AddPoints(string clientName, int points)
    {
        var b = Bonuses.FirstOrDefault(x => x.ClientName == clientName);
        if (b == null)
        {
            b = new MockBonus { ClientName = clientName, Points = 0 };
            Bonuses.Add(b);
        }
        b.Points += points;
        return b.Points;
    }

    private static void ValidateBooking(string clientName, string phone, DateTime time)
    {
        if (clientName.Length < 3) throw new ApiException("VALIDATION", "Ім'я клієнта має містити щонайменше 3 символи.");
        if (!PhoneRegex.IsMatch(phone)) throw new ApiException("VALIDATION", "Некоректний номер телефону.");
        if (time <= DateTime.Now) throw new ApiException("VALIDATION", "Час запису має бути в майбутньому.");
    }

    private static MockService FindService(int id) =>
        Services.FirstOrDefault(s => s.Id == id) ?? throw new ApiException("NOT_FOUND", "Послугу не знайдено.");

    private static MockBooking FindBooking(int id) =>
        Bookings.FirstOrDefault(b => b.Id == id) ?? throw new ApiException("NOT_FOUND", "Запис не знайдено.");

    private static ServiceDto ToDto(MockService s) => new()
    {
        Id = s.Id, Name = s.Name, Category = s.Category, Price = s.Price, Description = s.Description,
        AverageRating = s.AverageRating, RatingCount = s.RatingCount
    };

    private static BookingDto ToDto(MockBooking b, string serviceName) => new()
    {
        Id = b.Id, ClientName = b.ClientName, Phone = b.Phone, Time = b.Time.ToString("s"),
        ServiceId = b.ServiceId, ServiceName = serviceName, Completed = b.Completed
    };

    private static ReviewDto ToDto(MockReview r) => new()
    {
        Id = r.Id, ServiceId = r.ServiceId, ReviewerName = r.ReviewerName, Text = r.Text, Rating = r.Rating, CreatedAt = r.CreatedAt.ToString("s")
    };
}
