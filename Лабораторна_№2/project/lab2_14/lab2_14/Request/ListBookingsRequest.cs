using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Перегляд усіх записів на послуги (лаб. 2 – мок; службовий сценарій без окремої діаграми).</summary>
public static class ListBookingsRequest
{
    public static Task<List<BookingDto>> Send() =>
        MockServer.Run(MockServer.ListBookings);
}
