namespace OuterLoop.Consumer.Sample;

/// <summary>Tiny domain type so PRs have real code to review.</summary>
public sealed class Cart
{
    private readonly List<string> _items = [];

    public IReadOnlyList<string> Items => _items;

    /// <summary>Number of line items in the cart.</summary>
    public int ItemCount => _items.Count;

          /// <summary>True when the cart has no line items.</summary>
          public bool IsEmpty   =>   _items.Count==0;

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
