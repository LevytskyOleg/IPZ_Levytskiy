namespace lab4_14.Request;

/// <summary>Сценарій «Скасування запису на послугу»: команда cancelbooking.</summary>
public static class CancelBookingRequest
{
    public static async Task<bool> Send(int bookingId)
    {
        await NetworkClient.SendAsync(new { command = "cancelbooking", bookingId = bookingId });
        return true;
    }
}
