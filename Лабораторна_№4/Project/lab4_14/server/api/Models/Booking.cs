namespace lab4_14.Server.api.Models;

public class Booking
{
    public int Id { get; set; }
    public string ClientName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime Time { get; set; }
    public int ServiceId { get; set; }
    public bool Completed { get; set; }

    public Service Service { get; set; } = null!;
}
