using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Оновлення запису на послугу» (лаб. 2 – мок).</summary>
public static class UpdateBookingRequest
{
    public static Task<BookingDto> Send(int bookingId, string clientName, string phone, DateTime time) =>
        MockServer.Run(() => MockServer.UpdateBooking(bookingId, clientName, phone, time));
}
