using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Запис на послугу» (лаб. 2 – мок).</summary>
public static class AddBookingRequest
{
    public static Task<BookingDto> Send(string clientName, string phone, DateTime time, int serviceId) =>
        MockServer.Run(() => MockServer.AddBooking(clientName, phone, time, serviceId));
}
