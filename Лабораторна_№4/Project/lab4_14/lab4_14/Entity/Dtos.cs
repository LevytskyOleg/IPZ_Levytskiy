namespace lab4_14.Entity;

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public decimal AverageRating { get; set; }
    public int RatingCount { get; set; }
}

public class BookingDto
{
    public int Id { get; set; }
    public string ClientName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Time { get; set; } = "";
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = "";
    public bool Completed { get; set; }
}

public class ReviewDto
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string ReviewerName { get; set; } = "";
    public string Text { get; set; } = "";
    public int Rating { get; set; }
    public string CreatedAt { get; set; } = "";
}

public class BonusDto
{
    public string ClientName { get; set; } = "";
    public int Points { get; set; }
}
