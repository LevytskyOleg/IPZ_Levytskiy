using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Оцінка якості послуги»: команда rateservice.</summary>
public static class RateServiceRequest
{
    public static async Task<ServiceDto> Send(int serviceId, int rating)
    {
        var data = await NetworkClient.SendAsync(new { command = "rateservice", serviceId = serviceId, rating = rating });
        return NetworkClient.Read<ServiceDto>(data);
    }
}
