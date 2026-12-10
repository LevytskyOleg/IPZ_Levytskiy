using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Перегляд інформації про послугу»: команда servicedetails.</summary>
public static class ServiceDetailsRequest
{
    public static async Task<ServiceDto> Send(int serviceId)
    {
        var data = await NetworkClient.SendAsync(new { command = "servicedetails", serviceId = serviceId });
        return NetworkClient.Read<ServiceDto>(data);
    }
}
