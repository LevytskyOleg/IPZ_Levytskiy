using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Перегляд відгуків про послугу» (лаб. 2 – мок).</summary>
public static class GetReviewsRequest
{
    public static Task<List<ReviewDto>> Send(int serviceId) =>
        MockServer.Run(() => MockServer.GetReviews(serviceId));
}
