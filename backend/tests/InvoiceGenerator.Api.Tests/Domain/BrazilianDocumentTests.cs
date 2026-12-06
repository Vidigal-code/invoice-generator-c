using InvoiceGenerator.Api.Domain.Common;

namespace InvoiceGenerator.Api.Tests.Domain;

public sealed class BrazilianDocumentTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    [InlineData("11.222.333/0001-81")]
    [InlineData("11222333000181")]
    public void Valid_cpf_and_cnpj_are_accepted(string document) => Assert.True(BrazilianDocument.IsValid(document));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("52998224724")]
    [InlineData("11222333000180")]
    [InlineData("11111111111")]
    [InlineData("00000000000000")]
    [InlineData("123")]
    public void Invalid_documents_are_rejected(string? document) => Assert.False(BrazilianDocument.IsValid(document));

    [Theory]
    [InlineData("52998224725", "529.982.247-25")]
    [InlineData("11222333000181", "11.222.333/0001-81")]
    public void Documents_are_formatted_with_the_usual_mask(string digits, string expected) =>
        Assert.Equal(expected, BrazilianDocument.Format(digits));
}
