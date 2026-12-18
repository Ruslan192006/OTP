using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using Color = MigraDoc.DocumentObjectModel.Color;
using Colors = MigraDoc.DocumentObjectModel.Colors;

namespace FitnessClub.Reports;

internal sealed class PdfBuilder
{
    private static readonly Color[] SliceColors =
    [
        Color.FromRgb(30, 95, 155), Color.FromRgb(222, 130, 59),
        Color.FromRgb(43, 132, 103), Color.FromRgb(143, 89, 161)
    ];

    private readonly Document _document = new();
    private readonly Section _section;

    public PdfBuilder()
    {
        _document.Styles[StyleNames.Normal]!.Font.Name = "Arial";
        _document.Styles[StyleNames.Normal]!.Font.Size = 11;
        _document.Styles[StyleNames.Normal]!.ParagraphFormat.SpaceAfter = 8;
        _section = _document.AddSection();
        _section.PageSetup.PageFormat = PageFormat.A4;
        _section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
        _section.PageSetup.RightMargin = Unit.FromCentimeter(2);
    }

    public void AddHeading(string text)
    {
        _document.Info.Title = text;
        var paragraph = _section.AddParagraph(text);
        paragraph.Format.Font.Size = 20;
        paragraph.Format.Font.Bold = true;
        paragraph.Format.KeepWithNext = true;
    }

    public void AddText(string text) => _section.AddParagraph(text);

    public void AddPieChart(IReadOnlyList<(string Label, int Count)> slices)
    {
        if (slices.Count == 0)
        {
            AddText("За эту дату посещений нет.");
            return;
        }

        var chart = _section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(15);
        chart.Height = Unit.FromCentimeter(10);
        var series = chart.SeriesCollection.AddSeries();
        var total = slices.Sum(slice => slice.Count);
        var culture = CultureInfo.GetCultureInfo("ru-RU");
        foreach (var (slice, index) in slices.Select((slice, index) => (slice, index)))
        {
            var color = SliceColors[index % SliceColors.Length];
            var point = series.Add(slice.Count);
            point.FillFormat.Color = color;
            point.LineFormat.Color = slices.Count == 1 ? color : Colors.White;

            var legend = _section.AddParagraph();
            legend.AddFormattedText("■  ").Font.Color = color;
            string percentage = ((double)slice.Count / total).ToString("P1", culture);
            legend.AddText($"{slice.Label} — {slice.Count} ({percentage})");
        }
    }

    public void Save(Stream output)
    {
        var renderer = new PdfDocumentRenderer { Document = _document };

        renderer.RenderDocument();
        renderer.PdfDocument.Save(output, closeStream: false);
    }
}
