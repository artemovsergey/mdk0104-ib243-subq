using System.Globalization;

namespace Checkout;

public sealed record OrderLine(
    string Name, decimal Price, int Quantity, int? Discount)
{
    public static OrderLine? TryParse(string raw)
    {
        string[] parts = raw.Split(';');
        if (parts.Length != 4)
        {
            return null;
        }
        if (!decimal.TryParse(parts[1], NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal price))
        {
            return null;
        }
        if (!int.TryParse(parts[2], out int quantity))
        {
            return null;
        }
        int? discount = null;
        if (parts[3] != "-")
        {
            if (!int.TryParse(parts[3], out int value))
            {
                return null;
            }
            discount = value;
        }
        return new OrderLine(parts[0], price, quantity, discount);
    }

    public decimal Total()
    {
        decimal sum = Price * Quantity;
        decimal payable = sum * (100 - (Discount ?? 0)) / 100;
        return Math.Round(payable, 2, MidpointRounding.ToEven);
    }
}
