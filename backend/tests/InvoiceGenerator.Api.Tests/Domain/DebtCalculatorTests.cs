using InvoiceGenerator.Api.Domain.Debt;

namespace InvoiceGenerator.Api.Tests.Domain;

public sealed class DebtCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    [Fact]
    public void Overdue_installment_gets_penalty_and_pro_rata_interest()
    {
        var installments = new[] { TestRules.Installment(1, "2026-05-16", 1000.00m) };

        var item = Assert.Single(DebtCalculator.Calculate(installments, TestRules.Wallet(), Today).Installments);

        Assert.Equal(30, item.DaysOverdue);
        Assert.Equal(20.00m, item.Penalty);
        Assert.Equal(10.00m, item.Interest);
        Assert.Equal(1030.00m, item.Total);
    }

    [Fact]
    public void Interest_is_rounded_to_cents_per_installment()
    {
        var installments = new[] { TestRules.Installment(1, "2026-06-05", 350.00m) };

        var item = Assert.Single(DebtCalculator.Calculate(installments, TestRules.Wallet(), Today).Installments);

        Assert.Equal(10, item.DaysOverdue);
        Assert.Equal(7.00m, item.Penalty);
        Assert.Equal(1.17m, item.Interest);
        Assert.Equal(358.17m, item.Total);
    }

    [Theory]
    [InlineData("2026-06-15")]
    [InlineData("2026-07-01")]
    public void Installment_due_today_or_later_has_no_charges(string dueDate)
    {
        var installments = new[] { TestRules.Installment(1, dueDate, 500.00m) };

        var item = Assert.Single(DebtCalculator.Calculate(installments, TestRules.Wallet(), Today).Installments);

        Assert.Equal(0, item.DaysOverdue);
        Assert.Equal(0m, item.Penalty);
        Assert.Equal(0m, item.Interest);
        Assert.Equal(500.00m, item.Total);
    }

    [Fact]
    public void Totals_are_the_exact_sum_of_the_open_installments()
    {
        var renegotiated = TestRules.Installment(3, "2026-01-10", 999.00m);
        renegotiated.MarkRenegotiated();
        var installments = new[]
        {
            TestRules.Installment(2, "2026-06-05", 350.00m),
            TestRules.Installment(1, "2026-05-16", 1000.00m),
            renegotiated
        };

        var debt = DebtCalculator.Calculate(installments, TestRules.Wallet(), Today);

        Assert.Equal([1, 2], debt.Installments.Select(i => i.Number));
        Assert.Equal(1350.00m, debt.PrincipalAmount);
        Assert.Equal(27.00m, debt.PenaltyAmount);
        Assert.Equal(11.17m, debt.InterestAmount);
        Assert.Equal(1388.17m, debt.TotalAmount);
        Assert.Equal(Today, debt.ReferenceDate);
    }
}
