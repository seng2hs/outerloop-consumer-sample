using OuterLoop.Consumer.Sample;

namespace OuterLoop.Consumer.Sample.Tests;

public class DiscountCalculatorTests
{
    [Fact]
    public void Apply_TenPercent_ReducesTotal()
    {
        Assert.Equal(90m, DiscountCalculator.Apply(100m, 10m));
    }
}
