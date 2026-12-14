using System.Globalization;
using ClosedXML.Excel;
using RecallFinder.Models;

namespace RecallFinder.Data;

// Reads the FDA spreadsheet and saves each row as a Notice
public static class DataSeeder
{
    // Column positions in FDAdataset.xlsx
    private const int ColProductCode = 1;
    private const int ColProductCodeName = 2;
    private const int ColRegulationNumber = 3;
    private const int ColRecallNumber = 4;
    private const int ColDescription = 5;
    private const int ColTradeName = 6;
    private const int ColRecallClass = 7;
    private const int ColClassificationDate = 8;
    private const int ColPostedDate = 9;
    private const int ColTerminationDate = 10;
    private const int ColFeiNumber = 11;
    private const int ColFirmName = 12;
    private const int ColRecallReason = 13;

    // Returns how many notices were added (0 if the database already had data)
    public static int Seed(AppDbContext db, string excelPath)
    {
        if (db.Notices.Any())
        {
            return 0;
        }

        if (!File.Exists(excelPath))
        {
            throw new FileNotFoundException("FDA dataset not found", excelPath);
        }

        using var workbook = new XLWorkbook(excelPath);
        var sheet = workbook.Worksheet(1);
        var notices = new List<Notice>();

        // Skip the header row; RowsUsed already ignores fully empty rows
        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var recallNumber = ReadText(row.Cell(ColRecallNumber));
            if (string.IsNullOrEmpty(recallNumber))
            {
                continue;
            }

            notices.Add(new Notice
            {
                ProductCode = ReadText(row.Cell(ColProductCode)),
                ProductCodeName = ReadText(row.Cell(ColProductCodeName)),
                RegulationNumber = ReadText(row.Cell(ColRegulationNumber)),
                RecallNumber = recallNumber,
                ProductDescription = ReadText(row.Cell(ColDescription)),
                TradeName = NullIfEmpty(ReadText(row.Cell(ColTradeName))),
                RecallClass = (int)(ReadNumber(row.Cell(ColRecallClass)) ?? 0),
                ClassificationDate = ReadDate(row.Cell(ColClassificationDate)),
                PostedDate = ReadDate(row.Cell(ColPostedDate)),
                TerminationDate = ReadDate(row.Cell(ColTerminationDate)),
                FeiNumber = ReadNumber(row.Cell(ColFeiNumber)),
                FirmName = ReadText(row.Cell(ColFirmName)),
                RecallReason = ReadText(row.Cell(ColRecallReason))
            });
        }

        db.Notices.AddRange(notices);
        db.SaveChanges();
        return notices.Count;
    }

    // Reads a cell as clean text, removing the Excel carriage-return codes
    private static string ReadText(IXLCell cell)
    {
        return cell.GetFormattedString()
            .Replace("_x000D_", "")
            .Replace("\r", "")
            .Trim();
    }

    private static string? NullIfEmpty(string value)
    {
        return string.IsNullOrEmpty(value) ? null : value;
    }

    // Numbers are stored either as real numbers or as text (e.g. recall class "2" and 2)
    private static long? ReadNumber(IXLCell cell)
    {
        if (cell.DataType == XLDataType.Number)
        {
            return (long)cell.GetDouble();
        }

        return long.TryParse(ReadText(cell), out var number) ? number : null;
    }

    // Dates are stored either as real Excel dates or as US-style text (MM/dd/yyyy)
    private static DateTime? ReadDate(IXLCell cell)
    {
        if (cell.DataType == XLDataType.DateTime)
        {
            return cell.GetDateTime().Date;
        }

        var text = ReadText(cell);
        string[] formats = { "MM/dd/yyyy", "M/d/yyyy", "MM/dd/yyyy HH:mm:ss" };
        if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        return null;
    }
}
