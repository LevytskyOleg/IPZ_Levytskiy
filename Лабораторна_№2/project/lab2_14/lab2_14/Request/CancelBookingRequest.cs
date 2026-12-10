namespace lab2_14.Request;

/// <summary>Сценарій «Скасування запису на послугу» (лаб. 2 – мок).</summary>
public static class CancelBookingRequest
{
    public static Task<bool> Send(int bookingId) =>
        MockServer.Run(() =>
        {
            MockServer.CancelBooking(bookingId);
            return true;
        });
}
