using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Додавання відгуків про послугу»: команда addreview.</summary>
public static class AddReviewRequest
{
    public static async Task<ReviewDto> Send(int serviceId, string reviewerName, string text, int rating)
    {
        var data = await NetworkClient.SendAsync(new
        {
            command = "addreview", serviceId = serviceId, reviewerName = reviewerName, text = text, rating = rating
        });
        return NetworkClient.Read<ReviewDto>(data);
    }
}
