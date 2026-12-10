using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Оцінка якості послуги» (лаб. 2 – мок).</summary>
public static class RateServiceRequest
{
    public static Task<ServiceDto> Send(int serviceId, int rating) =>
        MockServer.Run(() => MockServer.RateService(serviceId, rating));
}
