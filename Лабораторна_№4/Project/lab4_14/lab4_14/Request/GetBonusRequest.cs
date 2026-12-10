using lab4_14.Entity;

namespace lab4_14.Request;

/// <summary>Сценарій «Бонусна система»: команда getbonus.</summary>
public static class GetBonusRequest
{
    public static async Task<BonusDto> Send(string clientName)
    {
        var data = await NetworkClient.SendAsync(new { command = "getbonus", clientName = clientName });
        return NetworkClient.Read<BonusDto>(data);
    }
}
