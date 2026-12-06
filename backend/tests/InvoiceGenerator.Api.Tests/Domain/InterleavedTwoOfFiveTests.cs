using InvoiceGenerator.Api.Domain.Billets;

namespace InvoiceGenerator.Api.Tests.Domain;

public sealed class InterleavedTwoOfFiveTests
{
    [Fact]
    public void Pair_interleaves_bars_of_the_first_digit_with_spaces_of_the_second()
    {
        var modules = InterleavedTwoOfFive.Encode("12");

        int[] start = [1, 1, 1, 1];
        int[] pair = [3, 1, 1, 3, 1, 1, 1, 1, 3, 3];
        int[] stop = [3, 1, 1];
        Assert.Equal([.. start, .. pair, .. stop], modules);
    }

    [Fact]
    public void Boleto_barcode_has_the_standard_width_in_modules()
    {
        var modules = InterleavedTwoOfFive.Encode("00193373700000001000500940144816060680935031");

        Assert.Equal(227, modules.Count);
        Assert.Equal(405, modules.Sum());
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12a4")]
    public void Content_must_be_an_even_number_of_digits(string content) =>
        Assert.Throws<ArgumentException>(() => InterleavedTwoOfFive.Encode(content));
}
