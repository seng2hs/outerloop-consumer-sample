namespace OuterLoop.Consumer.Sample;

/// <summary>Unrelated scope creep for Decision-1 training (D2).</summary>
public static class DiscountCalculator
{
    public static decimal Apply(decimal total, decimal percentOff) =>
        total * (1m - percentOff);
}
