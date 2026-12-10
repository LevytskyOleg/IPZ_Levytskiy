using lab4_14.Server.api.Models;
using lab4_14.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_14.Server.api.Services;

public class ServiceService
{
    private readonly AppDbContext _db;

    public ServiceService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Пошук послуг салону; порожній query повертає весь перелік.</summary>
    public async Task<List<Service>> SearchAsync(string query, CancellationToken ct)
    {
        var q = query.Trim();
        if (q.Length == 0) return await _db.Services.OrderBy(s => s.Name).ToListAsync(ct);
        var all = await _db.Services.ToListAsync(ct); // SQLite LIKE не розрізняє кирилицю – фільтруємо в пам'яті
        return all.Where(s => s.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || s.Category.Contains(q, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.Name).ToList();
    }

    public async Task<Service> DetailsAsync(int id, CancellationToken ct) =>
        await _db.Services.FirstOrDefaultAsync(s => s.Id == id, ct) ?? throw new AppException("NOT_FOUND", "Послугу не знайдено.");

    /// <summary>Оцінка якості послуги: нова оцінка враховується у середньому рейтингу.</summary>
    public async Task<Service> RateAsync(int id, int rating, CancellationToken ct)
    {
        if (rating < 1 || rating > 5) throw new AppException("VALIDATION", "Оцінка має бути від 1 до 5.");
        var service = await DetailsAsync(id, ct);
        var total = service.AverageRating * service.RatingCount + rating;
        service.RatingCount += 1;
        service.AverageRating = Math.Round(total / service.RatingCount, 2);
        await _db.SaveChangesAsync(ct);
        return service;
    }
}
