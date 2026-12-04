namespace AddisEats.Catalog;

public static class DeliveryFees
{
    public static decimal DeliveryFee(string area, bool isVip = false)
    {
        if (isVip)
        {
            return 0m;
        }

        return area switch
        {
            "Bole" => 50m,
            "Kazanchis" => 40m,
            "Piazza" => 60m,
            _ => 75m
        };
    }
}
