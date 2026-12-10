using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Оновлення запису на послугу»: команда updatebooking.</summary>
public static class UpdateBookingRequest
{
    public static async Task<BookingDto> Send(int bookingId, string clientName, string phone, DateTime time)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "updatebooking", bookingId = bookingId, clientName = clientName, phone = phone, time = time.ToString("s")
        });
        return NetworkClient.Read<BookingDto>(data);
    }
}
