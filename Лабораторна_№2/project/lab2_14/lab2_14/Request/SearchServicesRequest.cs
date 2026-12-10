using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Пошук послуг салону» (лаб. 2 – мок).</summary>
public static class SearchServicesRequest
{
    public static Task<List<ServiceDto>> Send(string query) =>
        MockServer.Run(() => MockServer.SearchServices(query));
}
