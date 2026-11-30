using AkmCRM.Application.Features.AuditLogs;
using AkmCRM.Domain.Entities;
using Xunit;

namespace AkmCRM.Application.Tests;

public class AuditLabelTests
{
    [Fact]
    public void Money_is_turkish_in_every_culture() => Assert.Equal("1.234,50 TL", AuditLabels.Money(1234.5m));

    [Fact]
    public void Missing_details_are_left_out()
    {
        Assert.Equal("#7 (Ad Soyad, Baret)", AuditLabels.Format(7, "Ad Soyad ", "Baret"));
        Assert.Equal("#7 (Baret)", AuditLabels.Format(7, null, "Baret"));
        Assert.Equal("#7", AuditLabels.For(new ScanData { Id = 7, BuildingName = " " }));
    }
}
