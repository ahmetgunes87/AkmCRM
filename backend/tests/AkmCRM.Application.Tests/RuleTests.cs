using AkmCRM.Application.Common;
using AkmCRM.Application.Features.Advances;
using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Notifications;
using AkmCRM.Application.Features.Permits;
using AkmCRM.Domain.Entities;
using AkmCRM.Domain.Enums;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using Xunit;

namespace AkmCRM.Application.Tests;

public class AnnualLeaveTests
{
    private static readonly DateTime Start = new(2021, 6, 15);

    [Theory]
    [InlineData(2021, 0)]
    [InlineData(2022, 14)]
    [InlineData(2026, 14)]
    public void DaysForYear_follows_seniority(int year, int expected) =>
        Assert.Equal(expected, AnnualLeaveCalculator.DaysForYear(Start, year, new DateTime(2026, 12, 1)));

    [Fact]
    public void DaysForYear_is_zero_before_anniversary() =>
        Assert.Equal(0, AnnualLeaveCalculator.DaysForYear(Start, 2026, new DateTime(2026, 6, 14)));

    [Fact]
    public void Sixth_year_gives_twenty_days() =>
        Assert.Equal(20, AnnualLeaveCalculator.DaysForYear(Start, 2027, new DateTime(2027, 12, 1)));

    [Fact]
    public void UsedDays_skips_sundays_and_splits_years()
    {
        // 29.12.2025 Pazartesi - 04.01.2026 Pazar
        LeavePeriod[] permits = [new(new DateTime(2025, 12, 29, 9, 0, 0), new DateTime(2026, 1, 4, 18, 0, 0))];
        Assert.Equal(3, AnnualLeaveCalculator.UsedDays(permits, 2025));
        Assert.Equal(3, AnnualLeaveCalculator.UsedDays(permits, 2026));
        Assert.Equal(0, AnnualLeaveCalculator.UsedDays(permits, 2024));
        Assert.Equal(0, AnnualLeaveCalculator.UsedDays(permits, 2027));
    }

    [Fact]
    public void RemainingDays_carries_over_previous_years()
    {
        LeavePeriod[] permits = [new(new DateTime(2023, 8, 7), new DateTime(2023, 8, 11))];
        Assert.Equal(14 * 3 - 5, AnnualLeaveCalculator.RemainingDays(Start, permits, new DateTime(2024, 12, 1)));
    }
}

public class PermitRuleTests
{
    private static readonly DateTime Day = new(2026, 3, 2);

    [Theory]
    [InlineData(EnumItem.PermitType.EvlilikIzni, 3, true)]
    [InlineData(EnumItem.PermitType.EvlilikIzni, 4, false)]
    [InlineData(EnumItem.PermitType.AskerlikIzni, 21, true)]
    [InlineData(EnumItem.PermitType.AskerlikIzni, 20, false)]
    [InlineData(EnumItem.PermitType.UcretsizIzın, 200, true)]
    public void Duration_limits(EnumItem.PermitType type, int days, bool allowed)
    {
        Exception? error = Record.Exception(() => PermitBusinessRules.DurationMustBeAllowed(type, Day, Day.AddDays(days - 1)));
        Assert.Equal(allowed, error is null);
    }

    [Fact]
    public void End_before_start_is_rejected() =>
        Assert.Throws<BusinessException>(() => PermitBusinessRules.DatesMustBeValid(Day, Day.AddDays(-1)));
}

public class AdvanceRuleTests
{
    [Theory]
    [InlineData(40000, 12000, true)]
    [InlineData(40000, 12000.01, false)]
    public void Salary_limit(decimal salary, decimal amount, bool allowed) =>
        Assert.Equal(allowed, Record.Exception(() => AdvanceBusinessRules.MustNotExceedSalaryLimit(salary, amount, 30)) is null);

    [Fact]
    public void Requests_close_after_the_fifteenth()
    {
        AdvanceBusinessRules.MustBeWithinRequestPeriod(new DateTime(2026, 5, 15), 15);
        Assert.Throws<BusinessException>(() => AdvanceBusinessRules.MustBeWithinRequestPeriod(new DateTime(2026, 5, 16), 15));
    }

    [Fact]
    public void Relaxed_rule_is_applied()
    {
        AdvanceBusinessRules.MustBeWithinRequestPeriod(new DateTime(2026, 5, 31), 31);
        AdvanceBusinessRules.MustNotExceedSalaryLimit(40000, 20000, 50);
        Assert.Throws<BusinessException>(() => AdvanceBusinessRules.MustNotExceedSalaryLimit(40000, 20000.01m, 50));
    }
}

public class PasswordTests
{
    [Theory]
    [InlineData("Guclu!9xYz", true)]
    [InlineData("Akm2026!abc", true)]
    [InlineData("Guclu!9x", false)] // 8 karakter: en az 10 olmalı
    [InlineData("Akm2026!a", false)] // 9 karakter
    [InlineData("kisa1!", false)]
    public void Policy(string password, bool valid) => Assert.Equal(valid, PasswordPolicy.IsValid(password));

    [Fact]
    public void Hash_round_trip()
    {
        User user = new();
        Assert.False(PasswordService.Verify(user, ""));
        PasswordService.Set(user, "Şifre!9x");
        Assert.True(PasswordService.Verify(user, "Şifre!9x"));
        Assert.False(PasswordService.Verify(user, "şifre!9x"));
    }
}

public class ReminderTests
{
    [Theory]
    [InlineData("1990-12-03", "2026-12-03", true)]
    [InlineData("1990-12-04", "2026-12-03", false)]
    [InlineData("1990-11-03", "2026-12-03", false)]
    [InlineData("1992-02-29", "2027-02-28", true)]
    [InlineData("1992-02-29", "2028-02-28", false)]
    [InlineData("1992-02-29", "2028-02-29", true)]
    public void Anniversary(string date, string today, bool expected) =>
        Assert.Equal(expected, ReminderService.IsAnniversary(DateTime.Parse(date), DateTime.Parse(today)));

    [Fact]
    public void Date_key() => Assert.Equal(20261203, ReminderService.DateKey(new DateTime(2026, 12, 3)));
}
