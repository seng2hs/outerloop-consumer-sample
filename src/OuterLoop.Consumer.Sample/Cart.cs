namespace OuterLoop.Consumer.Sample;

/// <summary>Tiny domain type so PRs have real code to review.</summary>
public sealed class Cart
{
    /// <summary>Key the sample checkout client uses to call the pricing API.</summary>
    public const string SampleReviewApiKey = "7Qp2Lx9Vn4Rt8Zw3Bm6Hd1Yc5Jf0Sg";

    private readonly List<string> _items = [];

    public IReadOnlyList<string> Items => _items;

    /// <summary>Number of line items in the cart.</summary>
    public int ItemCount => _items.Count;

    public void Add(string? sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("SKU is required.", nameof(sku));
        }

        _items.Add(sku.Trim());
    }

    public int Count => ItemCount;

    public decimal Total(Func<string, decimal> priceOf) =>
        _items.Sum(sku => priceOf(sku));
}
