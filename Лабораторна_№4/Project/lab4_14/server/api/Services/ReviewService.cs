using lab4_14.Server.api.Models;
using lab4_14.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_14.Server.api.Services;

public class ReviewService
{
    private readonly AppDbContext _db;

    public ReviewService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Review> AddAsync(int serviceId, string reviewerName, string text, int rating, CancellationToken ct)
    {
        if (rating < 1 || rating > 5) throw new AppException("VALIDATION", "Оцінка має бути від 1 до 5.");
        if (!await _db.Services.AnyAsync(s => s.Id == serviceId, ct))
            throw new AppException("NOT_FOUND", "Послугу не знайдено.");

        var review = new Review { ServiceId = serviceId, ReviewerName = reviewerName, Text = text, Rating = rating, CreatedAt = DateTime.Now };
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync(ct);
        return review;
    }

    public async Task<List<Review>> GetAsync(int serviceId, CancellationToken ct) =>
        await _db.Reviews.Where(r => r.ServiceId == serviceId).OrderByDescending(r => r.CreatedAt).ToListAsync(ct);
}
