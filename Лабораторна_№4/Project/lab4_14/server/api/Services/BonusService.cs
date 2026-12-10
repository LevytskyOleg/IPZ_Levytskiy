using lab4_14.Server.api.Models;
using lab4_14.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_14.Server.api.Services;

public class BonusService
{
    private readonly AppDbContext _db;

    public BonusService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Bonus> GetAsync(string clientName, CancellationToken ct) =>
        await _db.Bonuses.FirstOrDefaultAsync(b => b.ClientName == clientName, ct)
        ?? throw new AppException("USER_NOT_FOUND", "Клієнта з таким ім'ям не знайдено в бонусній програмі.");

    /// <summary>Нараховує бали клієнту, створюючи рахунок бонусної програми за потреби.</summary>
    public async Task<int> AddPointsAsync(string clientName, int points, CancellationToken ct)
    {
        var bonus = await _db.Bonuses.FirstOrDefaultAsync(b => b.ClientName == clientName, ct);
        if (bonus == null)
        {
            bonus = new Bonus { ClientName = clientName, Points = 0 };
            _db.Bonuses.Add(bonus);
        }
        bonus.Points += points;
        await _db.SaveChangesAsync(ct);
        return bonus.Points;
    }
}
