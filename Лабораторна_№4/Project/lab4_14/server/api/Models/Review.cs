namespace lab4_14.Server.api.Models;

public class Review
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string ReviewerName { get; set; } = "";
    public string Text { get; set; } = "";
    public int Rating { get; set; }
    public DateTime CreatedAt { get; set; }

    public Service Service { get; set; } = null!;
}
