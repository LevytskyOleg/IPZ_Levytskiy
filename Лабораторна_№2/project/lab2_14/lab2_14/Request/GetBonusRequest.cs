using lab2_14.Entity;

namespace lab2_14.Request;

/// <summary>Сценарій «Бонусна система» (лаб. 2 – мок).</summary>
public static class GetBonusRequest
{
    public static Task<BonusDto> Send(string clientName) =>
        MockServer.Run(() => MockServer.GetBonus(clientName));
}
