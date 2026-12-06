using InvoiceGenerator.Api.Domain.Common;

namespace InvoiceGenerator.Api.Tests.Domain;

public sealed class MoneyTests
{
    [Fact]
    public void Split_puts_the_rounding_difference_in_the_first_part()
    {
        var parts = Money.Split(100.00m, 3);

        Assert.Equal([33.34m, 33.33m, 33.33m], parts);
    }

    [Theory]
    [InlineData(2.345, 2.35)]
    [InlineData(2.344, 2.34)]
    [InlineData(19.085, 19.09)]
    public void Round_uses_half_away_from_zero(decimal value, decimal expected) =>
        Assert.Equal(expected, Money.Round(value));
}
