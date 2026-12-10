namespace lab2_14.Request;

/// <summary>Сценарій «Завершення запису» (лаб. 2 – мок): позначає запис виконаним і нараховує бонусні бали.</summary>
public static class CompleteBookingRequest
{
    public static Task<int> Send(int bookingId, int points) =>
        MockServer.Run(() => MockServer.CompleteBooking(bookingId, points));
}
