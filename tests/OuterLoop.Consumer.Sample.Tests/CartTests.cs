using OuterLoop.Consumer.Sample;

namespace OuterLoop.Consumer.Sample.Tests;

public class CartTests
{
    [Fact]
    public void Add_ValidSku_IncrementsCount()
    {
        var cart = new Cart();
        cart.Add("SKU-1");
        Assert.Equal(1, cart.Count);
        Assert.Equal(1, cart.ItemCount);
    }

    [Fact]
    public void Add_BlankSku_Throws()
    {
        var cart = new Cart();
        Assert.Throws<ArgumentException>(() => cart.Add("  "));
    }

    [Fact]
    public void Total_SumsPrices()
    {
        var cart = new Cart();
        cart.Add("A");
        cart.Add("B");
        var total = cart.Total(sku => sku == "A" ? 2m : 3m);
        Assert.Equal(5m, total);
    }

    [Fact]
    public void DistinctItemCount_CountsDuplicateSkuOnce()
    {
        var cart = new Cart();
        cart.Add("A");
        cart.Add("A");
        cart.Add("B");
        Assert.Equal(2, cart.DistinctItemCount);
        Assert.Equal(3, cart.ItemCount);
    }

    [Fact]
    public void EmptyCart_ReturnsZero()
    {
        var cart = new Cart();
        Assert.Equal(0m, cart.Total(_ => 9m));
    }
}
