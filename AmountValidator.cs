namespace AddisEats.Catalog;

public static class AmountValidator
{
    public static void ValidatePositiveAmount(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentException("ETB amount must be greater than zero.", nameof(amount));
        }
    }
}
