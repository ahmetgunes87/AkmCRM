using AkmCRM.Infrastructure;
using ClosedXML.Excel;
using Xunit;

namespace AkmCRM.Application.Tests;

public class ExcelTests
{
    [Fact]
    public void Dates_before_1900_are_written_as_text()
    {
        byte[] file = new ClosedXmlExporter().Export("Test", ["A", "B", "C"], [[DateTime.MinValue, new DateTime(2026, 1, 2), null]]);
        using XLWorkbook workbook = new(new MemoryStream(file));
        IXLWorksheet sheet = workbook.Worksheet(1);
        Assert.Equal("01.01.0001", sheet.Cell(2, 1).GetText());
        Assert.Equal(new DateTime(2026, 1, 2), sheet.Cell(2, 2).GetDateTime());
        Assert.True(sheet.Cell(2, 3).IsEmpty());
    }
}
