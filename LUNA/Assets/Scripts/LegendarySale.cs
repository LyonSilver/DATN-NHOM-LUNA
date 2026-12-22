using System;

internal static class LegendarySale
{
    private const int OpeningHourUtc = 6; // 13:00 ICT
    private const int ClosingHourUtc = 10; // 17:00 ICT

    public static bool IsOpen(DateTime utc) => utc.Hour >= OpeningHourUtc && utc.Hour < ClosingHourUtc;

    public static TimeSpan UntilChange(DateTime utc)
    {
        DateTime opening = utc.Date.AddHours(OpeningHourUtc);
        DateTime closing = utc.Date.AddHours(ClosingHourUtc);
        if (utc < opening) return opening - utc;
        if (utc < closing) return closing - utc;
        return opening.AddDays(1) - utc;
    }

    public static bool CanBuy(CardData card) =>
        CanBuy(card, DateTime.UtcNow);

    public static bool CanBuy(CardData card, DateTime utc) =>
        card.rarity != CardRarity.Legendary || IsOpen(utc);
}
