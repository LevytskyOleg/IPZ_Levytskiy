using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Перегляд інформації про послугу» (лаб. 2 – мок).</summary>
public static class ServiceDetailsRequest
{
    public static Task<ServiceDto> Send(int serviceId) =>
        MockServer.Run(() => MockServer.ServiceDetails(serviceId));
}
