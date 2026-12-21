using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OpenLeanPrint.Compose;

namespace OpenLeanPrint.App;

/// <summary>
/// Dialog asking how much to cut from each edge, in millimetres - either typed in,
/// or by picking a paper size to crop to from a chosen corner of the page.
/// The same trim is applied to every page of the job.
/// </summary>
public sealed class TrimDialog : Window
{
    private sealed record SizeChoice(string Name, double WidthMm, double HeightMm)
    {
        public override string ToString() =>
            WidthMm <= 0 ? Name : $"{Name}  ({WidthMm:0.#} x {HeightMm:0.#} mm)";
    }

    private static readonly SizeChoice[] Sizes =
    {
        new("None - use the edge amounts below", 0, 0),
        new("A3", 297, 420),
        new("A3 half - vertical", 148.5, 420),
        new("A4", 210, 297),
        new("A4 half - vertical", 105, 297),
        new("A5 (half of A4)", 148, 210),
        new("A5 half - vertical", 74, 210),
        new("A6 (quarter of A4)", 105, 148),
        new("A7", 74, 105),
        new("A8", 52, 74),
        new("DL (third of A4)", 99, 210),
        new("US Letter", 215.9, 279.4),
        new("US Legal", 215.9, 355.6),
        new("US Tabloid (11 x 17 in)", 279.4, 431.8),
        new("US Super B (13 x 19 in)", 330.2, 482.6),
        new("US Half Letter (5.5 x 8.5 in)", 139.7, 215.9),
        new("Photo 4 x 6 in", 101.6, 152.4),
        new("Photo 5 x 7 in", 127, 177.8),
    };

    private static readonly string[] Corners =
        { "Top left", "Top right", "Bottom left", "Bottom right", "Centre" };

    private readonly ComboBox _size = new() { Width = 250, ItemsSource = Sizes, SelectedIndex = 0 };
    private readonly ComboBox _orient = new() { Width = 250, ItemsSource = new[] { "Portrait", "Landscape" } };
    private readonly ComboBox _corner = new() { Width = 250, ItemsSource = Corners, SelectedIndex = 0 };
    private readonly TextBox _top = NewBox("0");
    private readonly TextBox _bottom = NewBox("0");
    private readonly TextBox _left = NewBox("0");
    private readonly TextBox _right = NewBox("0");
    private readonly TextBox _copies = NewBox("1");
    private readonly TextBlock _info = new()
    {
        TextWrapping = TextWrapping.Wrap,
        MaxWidth = 390,
        Margin = new Thickness(0, 12, 0, 0),
    };
    private readonly Button _ok = new()
    {
        Content = "Trim",
        IsDefault = true,
        MinWidth = 80,
        Margin = new Thickness(0, 0, 8, 0),
    };
    private readonly double _pageWidthMm;
    private readonly double _pageHeightMm;
    private bool _filling;
    private string? _note;

    /// <summary>The amount to cut from each edge of every page.</summary>
    public TrimMm Trim { get; private set; } = TrimMm.None;

    /// <summary>How many times each trimmed page is repeated (2 = two copies for a 2-up sheet).</summary>
    public int CopiesPerPage { get; private set; } = 1;

    public TrimDialog(byte[] pdf)
    {
        Title = "Trim pages";
        SizeToContent = SizeToContent.WidthAndHeight;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        if (TryFindResource("Chrome") is Brush chrome) Background = chrome;
        if (TryFindResource("Ink") is Brush ink) Foreground = ink;

        (_pageWidthMm, _pageHeightMm) = TrimService.PageSizeMm(pdf, 0);
        _orient.SelectedIndex = _pageWidthMm > _pageHeightMm ? 1 : 0;

        var panel = new StackPanel { Margin = new Thickness(18) };
        panel.Children.Add(new TextBlock
        {
            Text = "Crop each page to a paper size, or cut an amount off each edge. " +
                   "The original is kept - \"Reset trim\" brings it back.",
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 390,
            Margin = new Thickness(0, 0, 0, 12),
        });

        panel.Children.Add(Row("Crop to size", _size, ""));
        panel.Children.Add(Row("Orientation", _orient, ""));
        panel.Children.Add(Row("From the", _corner, ""));
        panel.Children.Add(new TextBlock
        {
            Text = "Edge amounts (you can still adjust these):",
            Margin = new Thickness(0, 12, 0, 4),
        });
        panel.Children.Add(Row("Top", _top));
        panel.Children.Add(Row("Bottom", _bottom));
        panel.Children.Add(Row("Left", _left));
        panel.Children.Add(Row("Right", _right));
        panel.Children.Add(Row("Copies of each page", _copies, ""));
        panel.Children.Add(_info);

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 16, 0, 0),
        };
        var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 80 };
        buttons.Children.Add(_ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        Content = panel;

        _size.SelectionChanged += (_, _) => ApplySize();
        _orient.SelectionChanged += (_, _) => ApplySize();
        _corner.SelectionChanged += (_, _) => ApplySize();

        foreach (var box in new[] { _top, _bottom, _left, _right })
            box.TextChanged += (_, _) => EdgeTyped();
        _copies.TextChanged += (_, _) => Recalculate();

        _ok.Click += (_, _) => DialogResult = true;
        Recalculate();
    }

    /// <summary>A paper size (with orientation and corner) was chosen: fill in the edge amounts.</summary>
    private void ApplySize()
    {
        if (_filling) return;
        if (_size.SelectedItem is not SizeChoice choice || choice.WidthMm <= 0)
        {
            _note = null;
            Recalculate();
            return;
        }

        double shortSide = Math.Min(choice.WidthMm, choice.HeightMm);
        double longSide = Math.Max(choice.WidthMm, choice.HeightMm);
        bool landscape = _orient.SelectedIndex == 1;
        double w = landscape ? longSide : shortSide;
        double h = landscape ? shortSide : longSide;

        // A page a fraction of a millimetre short of the size (595 pt is 209.9 mm)
        // still counts as that size; only a real shortfall is worth mentioning.
        _note = (w - _pageWidthMm > 1 || h - _pageHeightMm > 1)
            ? $"{choice.Name} is bigger than the page, so it is cropped to what fits."
            : null;
        w = Math.Min(w, _pageWidthMm);
        h = Math.Min(h, _pageHeightMm);

        double spareX = _pageWidthMm - w;
        double spareY = _pageHeightMm - h;

        // (left, top, right, bottom)
        var (left, top, right, bottom) = _corner.SelectedIndex switch
        {
            1 => (spareX, 0.0, 0.0, spareY),                         // top right
            2 => (0.0, spareY, spareX, 0.0),                         // bottom left
            3 => (spareX, spareY, 0.0, 0.0),                         // bottom right
            4 => (spareX / 2, spareY / 2, spareX / 2, spareY / 2),   // centre
            _ => (0.0, 0.0, spareX, spareY),                         // top left
        };

        _filling = true;
        _left.Text = Fmt(left);
        _top.Text = Fmt(top);
        _right.Text = Fmt(right);
        _bottom.Text = Fmt(bottom);
        _filling = false;

        Recalculate();
    }

    /// <summary>Someone typed an edge amount: the paper-size choice no longer describes it.</summary>
    private void EdgeTyped()
    {
        if (_filling) return;
        _note = null;
        if (_size.SelectedIndex != 0)
        {
            _filling = true;
            _size.SelectedIndex = 0;
            _filling = false;
        }
        Recalculate();
    }

    private void Recalculate()
    {
        bool okTop = TryMm(_top.Text, out double top);
        bool okBottom = TryMm(_bottom.Text, out double bottom);
        bool okLeft = TryMm(_left.Text, out double left);
        bool okRight = TryMm(_right.Text, out double right);
        bool okCopies = int.TryParse(_copies.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int copies)
                        && copies >= 1 && copies <= 50;

        double width = _pageWidthMm - left - right;
        double height = _pageHeightMm - top - bottom;
        bool fits = width >= 1 && height >= 1;
        bool numbers = okTop && okBottom && okLeft && okRight;

        _ok.IsEnabled = numbers && okCopies && fits;
        _info.Foreground = _ok.IsEnabled ? (TryFindResource("Ink") as Brush ?? Brushes.Black) : Brushes.Firebrick;

        if (!numbers) _info.Text = "Type each trim as a number of millimetres, for example 12.5";
        else if (!okCopies) _info.Text = "Copies must be a whole number from 1 to 50.";
        else if (!fits) _info.Text = "That would trim away the whole page.";
        else
        {
            _info.Text = $"Page size now: {_pageWidthMm:0.#} x {_pageHeightMm:0.#} mm\n" +
                         $"After trim: {width:0.#} x {height:0.#} mm";
            if (_note != null) _info.Text += "\n" + _note;
            Trim = new TrimMm(top, bottom, left, right);
            CopiesPerPage = copies;
        }
    }

    private static string Fmt(double mm) => Math.Max(0, mm).ToString("0.##", CultureInfo.CurrentCulture);

    private static bool TryMm(string text, out double value) =>
        (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
         double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) && value >= 0;

    private static TextBox NewBox(string text) =>
        new() { Text = text, Width = 70, Margin = new Thickness(4, 2, 4, 2) };

    private static StackPanel Row(string label, FrameworkElement control, string unit = "mm")
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
        row.Children.Add(new TextBlock { Text = label, Width = 130, VerticalAlignment = VerticalAlignment.Center });
        control.Margin = new Thickness(4, 2, 4, 2);
        row.Children.Add(control);
        row.Children.Add(new TextBlock
        {
            Text = unit,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(4, 0, 0, 0),
        });
        return row;
    }
}
