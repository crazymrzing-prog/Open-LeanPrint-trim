// WPF implicitly imports System.Windows.Shapes, whose Path would clash with
// System.IO.Path - the alias keeps the file-system one unambiguous.
using System.ComponentModel;
using OpenLeanPrint.Core;
using Path = System.IO.Path;

namespace OpenLeanPrint.App;

/// <summary>One PDF in the job pool, held in memory so re-imposing is instant.</summary>
public sealed class JobItem : INotifyPropertyChanged
{
    private PageSelection _pages = PageSelection.All;
    private byte[] _pdf = Array.Empty<byte>();
    private int _pageCount;
    private byte[]? _originalPdf;
    private int _originalPageCount;

    /// <summary>Turns the user asked for, by 1-based page number.</summary>
    public Dictionary<int, int> Rotations { get; } = new();

    public required string FilePath { get; init; }
    public required byte[] Pdf { get => _pdf; init => _pdf = value; }
    public required int PageCount { get => _pageCount; init => _pageCount = value; }

    /// <summary>True when the job currently holds a trimmed copy of the captured PDF.</summary>
    public bool IsTrimmed => _originalPdf != null;

    /// <summary>The PDF as it was captured. Trimming always starts from this, so it is non-destructive.</summary>
    public byte[] OriginalPdf => _originalPdf ?? _pdf;

    /// <summary>Swaps in a trimmed version of the PDF, keeping the original for Reset.</summary>
    public void ApplyTrimmed(byte[] trimmedPdf, int pageCount)
    {
        if (_originalPdf == null)
        {
            _originalPdf = _pdf;
            _originalPageCount = _pageCount;
        }
        _pdf = trimmedPdf;
        _pageCount = pageCount;
        PageStateChanged();
    }

    /// <summary>Goes back to the PDF exactly as it was captured.</summary>
    public void ResetTrim()
    {
        if (_originalPdf == null) return;
        _pdf = _originalPdf;
        _pageCount = _originalPageCount;
        _originalPdf = null;
        PageStateChanged();
    }

    // Page numbers and counts may have changed, so a page selection or turn
    // made earlier no longer means the same thing.
    private void PageStateChanged()
    {
        _pages = PageSelection.All;
        Rotations.Clear();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Pages)));
        NotifySummaryChanged();
    }

    /// <summary>Which of this job's pages to print. Defaults to all of them.</summary>
    public PageSelection Pages
    {
        get => _pages;
        set
        {
            _pages = value;
            // The list shows the selection, so it has to hear about the change.
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Pages)));
            NotifySummaryChanged();
        }
    }

    public string Name => Path.GetFileName(FilePath);

    /// <summary>What a screen reader announces for a row; the type name otherwise.</summary>
    public override string ToString() => Name;

    public string Summary
    {
        get
        {
            string pages = PageCount == 1 ? "1 page" : $"{PageCount} pages";
            if (IsTrimmed) pages += " \u00B7 trimmed";
            if (!_pages.IsAll) pages += $" \u00B7 printing {_pages}";
            if (Rotations.Count > 0) pages += $" \u00B7 {Rotations.Count} turned";
            return pages;
        }
    }

    /// <summary>The list shows the summary, so it has to hear when it changes.</summary>
    public void NotifySummaryChanged() =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Summary)));

    public event PropertyChangedEventHandler? PropertyChanged;
}
