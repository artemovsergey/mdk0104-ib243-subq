using Checkout;
using Xunit;

namespace Checkout.Tests;

public class OrderLineTests
{
    [Fact]
    public void TryParse_ReadsDotDecimal()
    {
        OrderLine? line = OrderLine.TryParse("Клавиатура;2499.90;2;5");

        Assert.NotNull(line);
        Assert.Equal(2499.90m, line.Price);
        Assert.Equal(2, line.Quantity);
        Assert.Equal(5, line.Discount);
    }

    [Fact]
    public void TryParse_TreatsCommaAsThousandsSeparator()
    {
        OrderLine? line = OrderLine.TryParse("Клавиатура;2499,90;2;5");

        Assert.NotNull(line);
        Assert.Equal(249990m, line.Price);
    }

    [Fact]
    public void TryParse_ReturnsNullForBadQuantity()
    {
        Assert.Null(OrderLine.TryParse("Мышь;899.00;две;0"));
    }

    [Fact]
    public void Total_AppliesDiscount()
    {
        var line = new OrderLine("Мышь", 1000m, 2, 10);

        Assert.Equal(1800.00m, line.Total());
    }

    [Fact]
    public void Total_WithoutDiscountUsesFullPrice()
    {
        var line = new OrderLine("Кабель", 149.50m, 4, null);

        Assert.Equal(598.00m, line.Total());
    }

    [Fact]
    public void Total_RoundsHalfToEven()
    {
        var line = new OrderLine("Булка", 10.045m, 1, null);

        Assert.Equal(10.04m, line.Total());
    }

    [Fact]
    public void Total_IsExactForMoney()
    {
        var line = new OrderLine("Булка", 0.10m, 3, null);

        Assert.Equal(0.30m, line.Total());
    }
}
