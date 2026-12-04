namespace AddisEats.Catalog;

public class FixedTwentyBirrDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => Math.Max(0m, amount - 20m);
}
