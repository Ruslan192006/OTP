using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace FitnessClub.Reports;

internal sealed class ExcelBuilder
{
    private const uint Title = 1;
    private const uint Header = 2;
    private const uint TableText = 3;
    private const uint TableNumber = 4;
    private const uint TableDate = 5;
    private const uint Total = 6;

    private readonly SheetData _rows = new();
    private Columns? _columns;

    public void AddHeading(string text) => _rows.Append(new Row(
        CreateCell(text, Title))
    { Height = 25, CustomHeight = true });

    public void AddText(string text) => _rows.Append(new Row(CreateCell(text, 0)));

    public void AddTable(string[] headers, IReadOnlyList<object?[]> rows, object?[] totals)
    {
        if (headers.Length == 0 || totals.Length != headers.Length
            || rows.Any(row => row.Length != headers.Length))
            throw new ArgumentException("Число ячеек в строках не совпадает с числом колонок.");
        if (_rows.ChildElements.Count + rows.Count + 2 > 1_048_576)
            throw new ArgumentException("В отчёте больше строк, чем поддерживает Excel. Сократите период.");

        _columns = MeasureColumns(headers, rows, totals);
        _rows.Append(new Row(headers.Select(header => CreateCell(header, Header))));
        _rows.Append(rows.Select(row => new Row(row.Select(value => CreateCell(value, value switch
        {
            DateTime => TableDate,
            int or decimal => TableNumber,
            _ => TableText
        })))));
        _rows.Append(new Row(totals.Select(value => CreateCell(value, Total))));
    }

    private static Columns MeasureColumns(string[] headers, IReadOnlyList<object?[]> rows, object?[] totals)
    {
        using var regular = new System.Drawing.Font("Calibri", 11);
        using var bold = new System.Drawing.Font("Calibri", 11, FontStyle.Bold);
        int digitWidth = MeasureText("0", regular);
        int dateWidth = MeasureText("00.00.0000", regular);
        return new Columns(headers.Select((header, index) =>
        {
            int widest = Math.Max(MeasureText(header, bold), MeasureText(totals[index], bold));
            foreach (var row in rows)
                widest = Math.Max(widest, row[index] is DateTime ? dateWidth : MeasureText(row[index], regular));

            return new Column
            {
                Min = (uint)index + 1,
                Max = (uint)index + 1,
                Width = Math.Min(255, Math.Ceiling((double)widest / digitWidth) + 2),
                CustomWidth = true
            };

        }));
    }

    private static int MeasureText(object? value, System.Drawing.Font font)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        if (string.IsNullOrEmpty(text))
            return 0;

        return text.Split('\n').Max(line => TextRenderer.MeasureText(line.TrimEnd('\r'), font, Size.Empty,
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width);
    }

    public void Save(Stream output)
    {
        using var file = SpreadsheetDocument.Create(output, SpreadsheetDocumentType.Workbook);
        var workbook = file.AddWorkbookPart();
        var styles = workbook.AddNewPart<WorkbookStylesPart>();
        styles.Stylesheet = CreateStyles();
        styles.Stylesheet.Save();
        var sheet = workbook.AddNewPart<WorksheetPart>();
        sheet.Worksheet = new Worksheet();
        if (_columns is not null)
            sheet.Worksheet.Append(_columns);
        sheet.Worksheet.Append(_rows);
        sheet.Worksheet.Save();
        workbook.Workbook = new Workbook(new Sheets(new Sheet
        {
            Id = workbook.GetIdOfPart(sheet),
            SheetId = 1U,
            Name = "Операции"
        }));
        workbook.Workbook.Save();
    }

    private static Cell CreateCell(object? value, uint style)
    {
        var cell = new Cell { StyleIndex = style };

        switch (value)
        {
            case null:
                break;
            case string text:
                cell.DataType = CellValues.InlineString;
                cell.InlineString = new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve });
                break;
            case DateTime date when date >= new DateTime(1900, 3, 1):
                cell.CellValue = new CellValue(date.ToOADate().ToString(CultureInfo.InvariantCulture));
                break;
            case DateTime date:
                cell.DataType = CellValues.InlineString;
                cell.InlineString = new InlineString(new Text(date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)));
                break;
            case int or decimal:
                cell.CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture)!);
                break;
            default:
                throw new ArgumentException("Неподдерживаемый тип ячейки Excel.", nameof(value));
        }
        return cell;
    }

    private static Stylesheet CreateStyles() => new(
        new NumberingFormats(new NumberingFormat { NumberFormatId = 164U, FormatCode = "dd.mm.yyyy" }),
        new Fonts(
            new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 16 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" })),
        new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
            new Fill(new PatternFill(new ForegroundColor { Rgb = "FFE6EDF4" }) { PatternType = PatternValues.Solid })),
        new Borders(new Border(), new Border(
            new LeftBorder { Style = BorderStyleValues.Thin },
            new RightBorder { Style = BorderStyleValues.Thin },
            new TopBorder { Style = BorderStyleValues.Thin },
            new BottomBorder { Style = BorderStyleValues.Thin })),
        new CellStyleFormats(new CellFormat()),
        new CellFormats(
            Format(),
            Format(font: 1),
            Format(font: 2, fill: 2, bordered: true, align: HorizontalAlignmentValues.Center),
            Format(bordered: true, align: HorizontalAlignmentValues.Left),
            Format(bordered: true, align: HorizontalAlignmentValues.Right),
            Format(bordered: true, align: HorizontalAlignmentValues.Center, numberFormat: 164),
            Format(font: 2, fill: 2, bordered: true)),
        new CellStyles(new CellStyle { Name = "Normal", FormatId = 0U, BuiltinId = 0U }));

    private static CellFormat Format(uint font = 0, uint fill = 0, bool bordered = false,
        HorizontalAlignmentValues? align = null, uint numberFormat = 0)
    {
        var format = new CellFormat
        {
            FormatId = 0U,
            FontId = font,
            FillId = fill,
            BorderId = bordered ? 1U : 0U,
            NumberFormatId = numberFormat,
            ApplyFont = font != 0,
            ApplyFill = fill != 0,
            ApplyBorder = bordered,
            ApplyNumberFormat = numberFormat != 0
        };

        if (align is { } alignment)
        {
            format.ApplyAlignment = true;
            format.Alignment = new Alignment { Horizontal = alignment };

        }
        return format;
    }
}
