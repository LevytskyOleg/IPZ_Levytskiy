using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Перегляд усіх записів на послуги (службовий сценарій без окремої діаграми).</summary>
public static class ListBookingsRequest
{
    public static async Task<List<BookingDto>> Send()
    {
        var data = await NetworkClient.SendAsync(new { command = "listbookings" });
        return NetworkClient.Read<List<BookingDto>>(data.GetProperty("bookings"));
    }
}
