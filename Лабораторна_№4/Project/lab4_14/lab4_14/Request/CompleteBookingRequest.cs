namespace lab4_14.Request;

/// <summary>Сценарій «Завершення запису»: команда completebooking (позначає виконаним і нараховує бали).</summary>
public static class CompleteBookingRequest
{
    public static async Task<int> Send(int bookingId, int points)
    {
        var data = await NetworkClient.SendAsync(new { command = "completebooking", bookingId = bookingId, points = points });
        return data.TryGetProperty("points", out var p) && p.TryGetInt32(out var n) ? n : 0;
    }
}
