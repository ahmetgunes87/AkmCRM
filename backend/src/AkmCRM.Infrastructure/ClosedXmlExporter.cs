using AkmCRM.Application.Common;
using ClosedXML.Excel;

namespace AkmCRM.Infrastructure;

public class ClosedXmlExporter : IExcelExporter
{
    // Excel 1900 öncesi tarihleri desteklemez; hatalı girilmiş tarihler metin olarak yazılır.
    private static XLCellValue ToCell(object? value) =>
        value is DateTime { Year: < 1900 } date ? date.ToString("dd.MM.yyyy") : XLCellValue.FromObject(value);

    public byte[] Export(string sheetName, IReadOnlyList<string> headers, IEnumerable<object?[]> rows)
    {
        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add(sheetName);
        for (int i = 0; i < headers.Count; i++)
            sheet.Cell(1, i + 1).Value = headers[i];
        sheet.Row(1).Style.Font.Bold = true;
        sheet.SheetView.FreezeRows(1);

        int row = 2;
        foreach (object?[] values in rows)
        {
            for (int i = 0; i < values.Length; i++)
                sheet.Cell(row, i + 1).Value = ToCell(values[i]);
            row++;
        }
        sheet.Columns().AdjustToContents(1, Math.Min(row, 200), 8, 50);

        using MemoryStream stream = new();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
