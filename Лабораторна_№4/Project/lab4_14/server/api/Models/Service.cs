namespace lab4_14.Server.api.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public decimal AverageRating { get; set; }
    public int RatingCount { get; set; }
}
