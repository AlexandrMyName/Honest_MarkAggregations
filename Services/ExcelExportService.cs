using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using IKAMark.Utils.Aggregations.Models.Aggregations;

namespace IKAMark.Utils.Aggregations.Services;

public interface IExcelExportService
{
    Task ExportAsync(IReadOnlyList<Aggregation> items, bool flatFormat, Stream output);
}

public class ExcelExportService : IExcelExportService
{
    public async Task ExportAsync(IReadOnlyList<Aggregation> items, bool flatFormat, Stream output)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Агрегации");

        worksheet.Cell(1, 1).Value = "Код агрегации";
        worksheet.Cell(1, 2).Value = "Внутренний код";
        worksheet.Cell(1, 3).Value = "Статус агрегации";
        worksheet.Cell(1, 4).Value = "Тип";
        worksheet.Cell(1, 5).Value = "PartyId";
        worksheet.Cell(1, 6).Value = "Кол-во внутр. кодов";

        var headerRange = worksheet.Range("A1:F1");
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#E2E8F0");

        int row = 2;
        if (flatFormat)
        {
            foreach (var agg in items)
            {
                var codes = agg.InternalCodes.Count > 0
                    ? agg.InternalCodes
                    : new List<string> { string.Empty };

                foreach (var code in codes)
                {
                    worksheet.Cell(row, 1).Value = agg.Code;
                    worksheet.Cell(row, 2).Value = code;
                    worksheet.Cell(row, 3).Value = agg.Status.ToString();
                    worksheet.Cell(row, 4).Value = agg.Type.ToString();
                    worksheet.Cell(row, 5).Value = agg.PartyId;
                    worksheet.Cell(row, 6).Value = agg.InternalCodes.Count;
                    row++;
                }
            }
        }
        else
        {
            foreach (var agg in items)
            {
                worksheet.Cell(row, 1).Value = agg.Code;
                worksheet.Cell(row, 2).Value = string.Join(", ", agg.InternalCodes);
                worksheet.Cell(row, 3).Value = agg.Status.ToString();
                worksheet.Cell(row, 4).Value = agg.Type.ToString();
                worksheet.Cell(row, 5).Value = agg.PartyId;
                worksheet.Cell(row, 6).Value = agg.InternalCodes.Count;
                row++;
            }
        }

        worksheet.Columns().AdjustToContents();
        workbook.SaveAs(output);
    }
}
