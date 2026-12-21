namespace OuterLoop.Consumer.Sample;

/// <summary>Applies a percentage discount to a cart total.</summary>
public static class DiscountCalculator
{
    public static decimal Apply(decimal total, decimal percent) =>
        Math.Round(total * (1 - (percent / 100m)), 2);
}
