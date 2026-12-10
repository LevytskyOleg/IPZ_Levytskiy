using lab4_14.Server.api.Models;
using lab4_14.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_14.Server.api.Services;

public class BookingService
{
    private static readonly System.Text.RegularExpressions.Regex PhoneRegex = new(@"^\+?\d{10,15}$");

    private readonly AppDbContext _db;
    private readonly BonusService _bonuses;

    public BookingService(AppDbContext db, BonusService bonuses)
    {
        _db = db;
        _bonuses = bonuses;
    }

    public async Task<Booking> AddAsync(string clientName, string phone, DateTime time, int serviceId, CancellationToken ct)
    {
        Validate(clientName, phone, time);
        if (!await _db.Services.AnyAsync(s => s.Id == serviceId, ct))
            throw new AppException("NOT_FOUND", "Послугу не знайдено.");

        var booking = new Booking { ClientName = clientName, Phone = phone, Time = time, ServiceId = serviceId };
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(ct);
        return booking;
    }

    public async Task<Booking> UpdateAsync(int id, string clientName, string phone, DateTime time, CancellationToken ct)
    {
        Validate(clientName, phone, time);
        var booking = await FindAsync(id, ct);
        booking.ClientName = clientName;
        booking.Phone = phone;
        booking.Time = time;
        await _db.SaveChangesAsync(ct);
        return booking;
    }

    public async Task CancelAsync(int id, CancellationToken ct)
    {
        var booking = await FindAsync(id, ct);
        _db.Bookings.Remove(booking);
        await _db.SaveChangesAsync(ct);
    }

    /// <summary>Завершення запису: позначка виконано + нарахування бонусних балів клієнту.</summary>
    public async Task<int> CompleteAsync(int id, int points, CancellationToken ct)
    {
        if (points < 0) throw new AppException("VALIDATION", "Кількість балів не може бути від'ємною.");
        var booking = await FindAsync(id, ct);
        if (booking.Completed) throw new AppException("CONFLICT", "Запис уже завершено.");
        booking.Completed = true;
        await _db.SaveChangesAsync(ct);
        return await _bonuses.AddPointsAsync(booking.ClientName, points, ct);
    }

    public async Task<List<Booking>> ListAsync(CancellationToken ct) =>
        await _db.Bookings.Include(b => b.Service).OrderBy(b => b.Time).ToListAsync(ct);

    private async Task<Booking> FindAsync(int id, CancellationToken ct) =>
        await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct) ?? throw new AppException("NOT_FOUND", "Запис не знайдено.");

    private static void Validate(string clientName, string phone, DateTime time)
    {
        if (clientName.Length < 3) throw new AppException("VALIDATION", "Ім'я клієнта має містити щонайменше 3 символи.");
        if (!PhoneRegex.IsMatch(phone)) throw new AppException("VALIDATION", "Некоректний номер телефону.");
        if (time <= DateTime.Now) throw new AppException("VALIDATION", "Час запису має бути в майбутньому.");
    }
}
