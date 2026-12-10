using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Перегляд відгуків про послугу»: команда getreviews.</summary>
public static class GetReviewsRequest
{
    public static async Task<List<ReviewDto>> Send(int serviceId)
    {
        var data = await NetworkClient.SendAsync(new { command = "getreviews", serviceId = serviceId });
        return NetworkClient.Read<List<ReviewDto>>(data.GetProperty("reviews"));
    }
}
