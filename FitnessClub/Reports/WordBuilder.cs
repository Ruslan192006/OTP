using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace FitnessClub.Reports;

internal sealed class WordBuilder
{
    private readonly Body _body = new();

    public void AddHeading(string text, int level = 1)
    {
        var paragraph = CreateParagraph(text, bold: true, fontSize: level == 1 ? "32" : "26");
        paragraph.PrependChild(new ParagraphProperties(
            new KeepNext(), new SpacingBetweenLines { Before = "240", After = "120" },
            new OutlineLevel { Val = level - 1 }));
        _body.Append(paragraph);
    }

    public void AddText(string text) => _body.Append(CreateParagraph(text));

    public void AddTable(IReadOnlyList<string[]> rows, int[] widths)
    {
        if (rows.Count == 0 || widths.Length == 0 || widths.Any(width => width <= 0)
            || rows.Any(row => row.Length != widths.Length))
            throw new ArgumentException("Строки и ширины колонок таблицы не согласованы.");

        var table = new Table(new TableProperties(
            new TableWidth { Type = TableWidthUnitValues.Dxa, Width = widths.Sum().ToString() },
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4U },
                new LeftBorder { Val = BorderValues.Single, Size = 4U },
                new BottomBorder { Val = BorderValues.Single, Size = 4U },
                new RightBorder { Val = BorderValues.Single, Size = 4U },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4U },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4U }),
            new TableLayout { Type = TableLayoutValues.Fixed }),
            new TableGrid(widths.Select(width => new GridColumn { Width = width.ToString() })));
        table.Append(CreateRow(rows.First(), widths, header: true));
        table.Append(rows.Skip(1).Select(row => CreateRow(row, widths, header: false)));
        _body.Append(table);
    }

    public void Save(Stream output)
    {
        using var file = WordprocessingDocument.Create(output, WordprocessingDocumentType.Document);
        var main = file.AddMainDocumentPart();
        _body.Append(new SectionProperties(
            new PageSize { Width = 11906U, Height = 16838U },
            new PageMargin
            {
                Top = 1440,
                Bottom = 1440,
                Left = 1440U,
                Right = 1440U,
                Header = 720U,
                Footer = 720U,
                Gutter = 0U
            }));
        main.Document = new Document(_body);
        main.Document.Save();
    }

    private static TableRow CreateRow(string[] values, int[] widths, bool header)
    {
        var row = new TableRow();
        if (header)
            row.Append(new TableRowProperties(new TableHeader()));

        row.Append(values.Select((value, index) =>
        {
            var properties = new TableCellProperties(new TableCellWidth
            {
                Type = TableWidthUnitValues.Dxa,
                Width = widths[index].ToString()
            });
            if (header)
                properties.Append(new Shading { Fill = "E6EDF4", Val = ShadingPatternValues.Clear });
            return new TableCell(properties, CreateParagraph(value, header));
        }));
        return row;
    }

    private static Paragraph CreateParagraph(string value, bool bold = false, string fontSize = "22")
    {
        var properties = new RunProperties(new RunFonts { Ascii = "Arial", HighAnsi = "Arial" });
        if (bold)
            properties.Append(new Bold());
        properties.Append(new FontSize { Val = fontSize });
        return new Paragraph(new Run(properties, new Text(value) { Space = SpaceProcessingModeValues.Preserve }));
    }
}
