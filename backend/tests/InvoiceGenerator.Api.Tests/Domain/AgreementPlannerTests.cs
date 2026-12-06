using InvoiceGenerator.Api.Domain.Agreements;
using InvoiceGenerator.Api.Domain.Common;
using InvoiceGenerator.Api.Domain.Debt;

namespace InvoiceGenerator.Api.Tests.Domain;

public sealed class AgreementPlannerTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);
    private static readonly DateOnly FirstDueDate = new(2026, 6, 20);

    /// <summary>Principal 1.350,00 + encargos 38,17 = 1.388,17.</summary>
    private static DebtCalculation Debt() => DebtCalculator.Calculate(
        [TestRules.Installment(1, "2026-05-16", 1000.00m), TestRules.Installment(2, "2026-06-05", 350.00m)],
        TestRules.Wallet(),
        Today);

    [Fact]
    public void Single_payment_gets_half_of_the_charges_as_discount()
    {
        var plan = AgreementPlanner.Plan(Debt(), TestRules.Wallet(), 1, FirstDueDate, Today);

        Assert.Equal(50m, plan.ChargesDiscountPercent);
        Assert.Equal(19.09m, plan.DiscountAmount);
        Assert.Equal(1369.08m, plan.TotalAmount);
        var installment = Assert.Single(plan.Installments);
        Assert.Equal(new PlannedInstallment(1, FirstDueDate, 1369.08m), installment);
    }

    [Fact]
    public void Up_to_six_installments_get_the_intermediate_discount()
    {
        var plan = AgreementPlanner.Plan(Debt(), TestRules.Wallet(), 3, FirstDueDate, Today);

        Assert.Equal(20m, plan.ChargesDiscountPercent);
        Assert.Equal(7.63m, plan.DiscountAmount);
        Assert.Equal(1380.54m, plan.TotalAmount);
        Assert.Equal([460.18m, 460.18m, 460.18m], plan.Installments.Select(i => i.Amount));
    }

    [Fact]
    public void Rounding_difference_goes_to_the_first_installment_and_the_sum_matches_the_total()
    {
        var plan = AgreementPlanner.Plan(Debt(), TestRules.Wallet(), 12, FirstDueDate, Today);

        Assert.Equal(0m, plan.DiscountAmount);
        Assert.Equal(1388.17m, plan.TotalAmount);
        Assert.Equal(115.69m, plan.Installments[0].Amount);
        Assert.All(plan.Installments.Skip(1), installment => Assert.Equal(115.68m, installment.Amount));
        Assert.Equal(plan.TotalAmount, plan.Installments.Sum(i => i.Amount));
    }

    [Fact]
    public void Installments_are_due_monthly_from_the_first_due_date()
    {
        var plan = AgreementPlanner.Plan(Debt(), TestRules.Wallet(), 3, FirstDueDate, Today);

        Assert.Equal(
            [new DateOnly(2026, 6, 20), new DateOnly(2026, 7, 20), new DateOnly(2026, 8, 20)],
            plan.Installments.Select(i => i.DueDate));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Installments_count_outside_the_wallet_limit_is_rejected(int installmentsCount) =>
        Assert.Throws<DomainRuleException>(
            () => AgreementPlanner.Plan(Debt(), TestRules.Wallet(), installmentsCount, FirstDueDate, Today));

    [Theory]
    [InlineData("2026-06-14")]
    [InlineData("2026-06-26")]
    public void First_due_date_outside_the_allowed_window_is_rejected(string firstDueDate) =>
        Assert.Throws<DomainRuleException>(() => AgreementPlanner.Plan(
            Debt(),
            TestRules.Wallet(),
            1,
            DateOnly.Parse(firstDueDate, System.Globalization.CultureInfo.InvariantCulture),
            Today));

    [Theory]
    [InlineData("2026-06-15")]
    [InlineData("2026-06-25")]
    public void First_due_date_on_the_window_limits_is_accepted(string firstDueDate)
    {
        var dueDate = DateOnly.Parse(firstDueDate, System.Globalization.CultureInfo.InvariantCulture);

        var plan = AgreementPlanner.Plan(Debt(), TestRules.Wallet(), 1, dueDate, Today);

        Assert.Equal(dueDate, plan.Installments[0].DueDate);
    }

    [Fact]
    public void Installment_below_the_wallet_minimum_is_rejected() =>
        Assert.Throws<DomainRuleException>(() => AgreementPlanner.Plan(
            Debt(),
            TestRules.Wallet(minInstallmentAmount: 200m),
            12,
            FirstDueDate,
            Today));

    [Fact]
    public void Contract_without_open_installments_cannot_be_negotiated()
    {
        var empty = DebtCalculator.Calculate([], TestRules.Wallet(), Today);

        Assert.Throws<DomainRuleException>(() => AgreementPlanner.Plan(empty, TestRules.Wallet(), 1, FirstDueDate, Today));
    }
}
