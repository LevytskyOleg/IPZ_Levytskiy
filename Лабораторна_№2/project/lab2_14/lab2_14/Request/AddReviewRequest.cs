using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Додавання відгуків про послугу» (лаб. 2 – мок).</summary>
public static class AddReviewRequest
{
    public static Task<ReviewDto> Send(int serviceId, string reviewerName, string text, int rating) =>
        MockServer.Run(() => MockServer.AddReview(serviceId, reviewerName, text, rating));
}
