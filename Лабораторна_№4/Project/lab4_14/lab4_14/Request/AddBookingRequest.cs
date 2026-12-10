using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Запис на послугу»: команда addbooking.</summary>
public static class AddBookingRequest
{
    public static async Task<BookingDto> Send(string clientName, string phone, DateTime time, int serviceId)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "addbooking", clientName = clientName, phone = phone, time = time.ToString("s"), serviceId = serviceId
        });
        return NetworkClient.Read<BookingDto>(data);
    }
}
