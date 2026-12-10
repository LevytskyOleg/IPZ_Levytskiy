using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using lab4_14.Server.api.Protocol;
using lab4_14.Server.api.Services;
using Microsoft.EntityFrameworkCore;

namespace lab4_14.Server.api;

/// <summary>Розбирає JSON-запит, викликає потрібний сервіс і завжди повертає JSON-відповідь. Без облікових записів –
/// система адміністрування клієнтів салону працює без авторизації (діаграми лаби 1 не містять сценарію входу).</summary>
public class CommandDispatcher
{
    private readonly ILogger<CommandDispatcher> _logger;

    public CommandDispatcher(ILogger<CommandDispatcher> logger)
    {
        _logger = logger;
    }

    public async Task<string> HandleAsync(string json, IServiceProvider services, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        string command = "?";
        try
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new AppException("BAD_JSON", "Порожній запит: очікується JSON-об'єкт.");

            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON.");
            }

            using (doc)
            {
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON-об'єкт.");

                var req = new Req(doc.RootElement);
                command = req.Command;
                var reply = await ExecuteAsync(command, req, services, ct);
                _logger.LogInformation("{Command} → OK ({Ms} мс)", command, sw.ElapsedMilliseconds);
                return reply;
            }
        }
        catch (AppException ex)
        {
            _logger.LogWarning("{Command} → {Code}: {Message}", command, ex.Code, ex.Message);
            return Responses.Fail(ex.Code, ex.Message);
        }
        catch (OperationCanceledException)
        {
            throw; // таймаут/зупинку обробляє TcpServer
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "{Command}: помилка запису в БД", command);
            return Responses.Fail("DB_ERROR", "Не вдалося зберегти дані в базі. Спробуйте ще раз.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Command}: непередбачена помилка", command);
            return Responses.Fail("INTERNAL", "Внутрішня помилка сервера. Спробуйте пізніше.");
        }
    }

    private async Task<string> ExecuteAsync(string command, Req req, IServiceProvider sp, CancellationToken ct)
    {
        switch (command)
        {
            case "ping":
                return Responses.Ok(new { time = DateTime.Now.ToString("s") });

            case "searchservices":
            {
                var list = await sp.GetRequiredService<ServiceService>().SearchAsync(req.String("query", 100, allowEmpty: true), ct);
                return Responses.Ok(new { total = list.Count, services = list.Select(ToDto) });
            }
            case "servicedetails":
                return Responses.Ok(ToDto(await sp.GetRequiredService<ServiceService>().DetailsAsync(req.Int("serviceId"), ct)));

            case "rateservice":
                return Responses.Ok(ToDto(await sp.GetRequiredService<ServiceService>().RateAsync(req.Int("serviceId"), req.Int("rating"), ct)),
                    "Дякуємо за оцінку!");

            case "addbooking":
            {
                var time = ParseTime(req.String("time", 40));
                var b = await sp.GetRequiredService<BookingService>().AddAsync(
                    req.String("clientName", 100), req.String("phone", 20), time, req.Int("serviceId"), ct);
                return Responses.Ok(ToDto(b), "Запис на послугу успішно створено.");
            }
            case "updatebooking":
            {
                var time = ParseTime(req.String("time", 40));
                var b = await sp.GetRequiredService<BookingService>().UpdateAsync(
                    req.Int("bookingId"), req.String("clientName", 100), req.String("phone", 20), time, ct);
                return Responses.Ok(ToDto(b), "Запис оновлено.");
            }
            case "cancelbooking":
                await sp.GetRequiredService<BookingService>().CancelAsync(req.Int("bookingId"), ct);
                return Responses.Ok(null, "Запис на послугу скасовано.");

            case "completebooking":
            {
                var points = await sp.GetRequiredService<BookingService>().CompleteAsync(req.Int("bookingId"), req.Int("points"), ct);
                return Responses.Ok(new { points }, "Запис завершено, бали нараховано.");
            }
            case "listbookings":
            {
                var list = await sp.GetRequiredService<BookingService>().ListAsync(ct);
                return Responses.Ok(new { bookings = list.Select(ToDto) });
            }
            case "getreviews":
            {
                var list = await sp.GetRequiredService<ReviewService>().GetAsync(req.Int("serviceId"), ct);
                return Responses.Ok(new { reviews = list.Select(ToDto) });
            }
            case "addreview":
            {
                var rv = await sp.GetRequiredService<ReviewService>().AddAsync(
                    req.Int("serviceId"), req.String("reviewerName", 100), req.String("text", 1000), req.Int("rating"), ct);
                return Responses.Ok(ToDto(rv), "Відгук успішно додано.");
            }
            case "getbonus":
            {
                var b = await sp.GetRequiredService<BonusService>().GetAsync(req.String("clientName", 100), ct);
                return Responses.Ok(new { b.ClientName, b.Points });
            }

            default:
                throw new AppException("UNKNOWN_COMMAND", $"Невідома команда '{command}'.");
        }
    }

    private static DateTime ParseTime(string s)
    {
        if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            throw new AppException("INVALID_FIELD", "Поле 'time' має бути коректною датою й часом.");
        return t;
    }

    private static object ToDto(Models.Service s) => new
        { s.Id, s.Name, s.Category, s.Price, s.Description, s.AverageRating, s.RatingCount };

    private static object ToDto(Models.Booking b) => new
        { b.Id, b.ClientName, b.Phone, time = b.Time.ToString("s"), b.ServiceId, serviceName = b.Service?.Name, b.Completed };

    private static object ToDto(Models.Review r) => new
        { r.Id, r.ServiceId, r.ReviewerName, r.Text, r.Rating, createdAt = r.CreatedAt.ToString("s") };
}
