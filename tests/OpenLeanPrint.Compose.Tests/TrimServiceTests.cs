using OpenLeanPrint.Compose;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using Xunit;

namespace OpenLeanPrint.Compose.Tests;

public class TrimServiceTests
{
    private static string MakeA4(string name)
    {
        var path = Path.Combine(Path.GetTempPath(), name);
        using var doc = new PdfDocument();
        var page = doc.AddPage();
        page.Width = XUnit.FromMillimeter(210);
        page.Height = XUnit.FromMillimeter(297);
        using (var gfx = XGraphics.FromPdfPage(page))
            gfx.DrawRectangle(XBrushes.Black, 50, 50, 200, 100);
        doc.Save(path);
        return path;
    }

    [Fact]
    public void Trim_reduces_page_size_by_the_trim_amounts()
    {
        var src = MakeA4("trim-src-1.pdf");
        var dst = Path.Combine(Path.GetTempPath(), "trim-out-1.pdf");

        TrimService.Trim(src, dst, _ => new TrimMm(Top: 10, Bottom: 20, Left: 30, Right: 40));

        using var result = PdfReader.Open(dst, PdfDocumentOpenMode.Import);
        Assert.Equal(1, result.PageCount);
        Assert.Equal(140, result.Pages[0].Width.Millimeter, 1);   // 210 - 30 - 40
        Assert.Equal(267, result.Pages[0].Height.Millimeter, 1);  // 297 - 10 - 20
    }

    [Fact]
    public void Copies_per_page_writes_each_page_twice()
    {
        var src = MakeA4("trim-src-2.pdf");
        var dst = Path.Combine(Path.GetTempPath(), "trim-out-2.pdf");

        TrimService.Trim(src, dst, _ => TrimMm.None, copiesPerPage: 2);

        using var result = PdfReader.Open(dst, PdfDocumentOpenMode.Import);
        Assert.Equal(2, result.PageCount);
    }

    [Fact]
    public void Trimming_away_the_whole_page_throws()
    {
        var src = MakeA4("trim-src-3.pdf");
        var dst = Path.Combine(Path.GetTempPath(), "trim-out-3.pdf");

        Assert.Throws<ArgumentException>(() =>
            TrimService.Trim(src, dst, _ => new TrimMm(0, 0, 150, 100)));
    }
}
