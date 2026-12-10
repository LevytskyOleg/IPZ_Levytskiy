using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Пошук послуг салону»: команда searchservices.</summary>
public static class SearchServicesRequest
{
    public static async Task<List<ServiceDto>> Send(string query)
    {
        var data = await NetworkClient.SendAsync(new { command = "searchservices", query = query });
        return NetworkClient.Read<List<ServiceDto>>(data.GetProperty("services"));
    }
}
