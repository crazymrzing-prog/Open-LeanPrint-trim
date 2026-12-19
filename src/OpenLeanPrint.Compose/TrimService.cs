using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace OpenLeanPrint.Compose;

/// <summary>Amount to cut from each edge of the page, in millimetres.</summary>
public readonly record struct TrimMm(double Top, double Bottom, double Left, double Right)
{
    public static readonly TrimMm None = new(0, 0, 0, 0);
}

public static class TrimService
{
    private static double Pt(double mm) => mm * 72.0 / 25.4;
    private static double Mm(double pt) => pt * 25.4 / 72.0;

    /// <summary>Size in mm that a page will have after trimming.</summary>
    public static (double WidthMm, double HeightMm) TrimmedSize(string sourcePdf, int pageIndex, TrimMm t)
    {
        using var form = XPdfForm.FromFile(sourcePdf);
        form.PageIndex = pageIndex;
        return (Mm(form.PointWidth) - t.Left - t.Right, Mm(form.PointHeight) - t.Top - t.Bottom);
    }

    /// <summary>Writes a NEW pdf containing the trimmed pages. The original is not changed.
    /// copiesPerPage = 2 writes every trimmed page twice in a row.</summary>
    public static void Trim(string sourcePdf, string outputPdf,
                            Func<int, TrimMm> trimForPage, int copiesPerPage = 1)
    {
        if (copiesPerPage < 1) throw new ArgumentOutOfRangeException(nameof(copiesPerPage));

        using var form = XPdfForm.FromFile(sourcePdf);
        using var doc = new PdfDocument();

        for (int i = 0; i < form.PageCount; i++)
        {
            form.PageIndex = i;
            var t = trimForPage(i);
            double w = form.PointWidth - Pt(t.Left + t.Right);
            double h = form.PointHeight - Pt(t.Top + t.Bottom);
            if (w <= 1 || h <= 1)
                throw new ArgumentException($"Trim removes the whole of page {i + 1}.");

            for (int c = 0; c < copiesPerPage; c++)
            {
                var page = doc.AddPage();
                page.Width = w;
                page.Height = h;
                using var gfx = XGraphics.FromPdfPage(page);
                gfx.DrawImage(form, -Pt(t.Left), -Pt(t.Top), form.PointWidth, form.PointHeight);
            }
        }
        doc.Save(outputPdf);
    }

    /// <summary>Size in mm of one page of an in-memory PDF.</summary>
    public static (double WidthMm, double HeightMm) PageSizeMm(byte[] pdf, int pageIndex)
    {
        var tmp = Path.Combine(Path.GetTempPath(), "olp-size-" + Guid.NewGuid().ToString("N") + ".pdf");
        File.WriteAllBytes(tmp, pdf);
        try
        {
            using var form = XPdfForm.FromFile(tmp);
            form.PageIndex = pageIndex;
            return (Mm(form.PointWidth), Mm(form.PointHeight));
        }
        finally { TryDelete(tmp); }
    }

    /// <summary>Trims an in-memory PDF and returns the new PDF bytes plus its page count.</summary>
    public static byte[] TrimBytes(byte[] pdf, Func<int, TrimMm> trimForPage,
                                   int copiesPerPage, out int pageCount)
    {
        var id = Guid.NewGuid().ToString("N");
        var src = Path.Combine(Path.GetTempPath(), "olp-trim-src-" + id + ".pdf");
        var dst = Path.Combine(Path.GetTempPath(), "olp-trim-out-" + id + ".pdf");
        File.WriteAllBytes(src, pdf);
        try
        {
            Trim(src, dst, trimForPage, copiesPerPage);
            var bytes = File.ReadAllBytes(dst);
            using (var form = XPdfForm.FromFile(dst))
                pageCount = form.PageCount;
            return bytes;
        }
        finally
        {
            TryDelete(src);
            TryDelete(dst);
        }
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { /* temp file; Windows cleans it up eventually */ }
    }
}
