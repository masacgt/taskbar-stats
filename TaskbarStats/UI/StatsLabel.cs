using TaskbarStats.Models;

namespace TaskbarStats.UI;

/// <summary>A non-activating metrics strip beside the taskbar.</summary>
public sealed class StatsLabel : Form
{
    private const int WsExNoActivate = 0x08000000;
    private const int WsExToolWindow = 0x00000080;
    private const int MarginRight = 12;
    private const int MarginBottom = 6;
    private const int LabelHeight = 22;
    private const TextFormatFlags TextFlags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
        | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;

    private readonly record struct Segment(string Label, string Text);
    private readonly record struct PlacedSegment(Segment Segment, Rectangle Bounds);

    private readonly StatsHistory _history;
    private readonly HoverGraph _graph = new();
    private Segment[] _segments =
    [
        new("CPU", "CPU  --%"), new("RAM", "RAM  --%"), new("GPU", "GPU  --%"),
        new("VRAM", "VRAM  --%"), new("LAN", "LAN   --"), new("WIFI", "WIFI   --"),
    ];
    private PlacedSegment[] _placed = [];
    private bool _inside;

    public StatsLabel(StatsHistory history)
    {
        _history = history;
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        BackColor = Color.FromArgb(12, 12, 12);
        ForeColor = Color.FromArgb(240, 240, 240);
        Font = new Font("Consolas", 8.25f, FontStyle.Bold);
        Text = string.Join("  ", _segments.Select(segment => segment.Text));
        MeasureSegments();
        Location = ComputeLocation();
        DoubleBuffered = true;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= WsExNoActivate | WsExToolWindow;
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        MeasureSegments();
        Location = ComputeLocation();
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        MeasureSegments();
        Location = ComputeLocation();
        if (_inside) UpdateGraph(PointToClient(Cursor.Position));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        foreach (var placed in _placed)
            TextRenderer.DrawText(e.Graphics, placed.Segment.Text, Font, placed.Bounds, ForeColor, TextFlags);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Utils.CrashLog.Write($"label shown: location={Location}, size={Size}", null);
    }

    public void UpdateSample(SystemStatsSample sample, string[] labels)
    {
        try
        {
            Segment[] next = labels.Select(label => new Segment(label, StatsFormatter.FormatSegment(sample, label))).ToArray();
            if (!_segments.SequenceEqual(next))
            {
                _segments = next;
                Text = string.Join("  ", next.Select(segment => segment.Text));
                MeasureSegments();
                Invalidate();
            }

            Location = ComputeLocation();
            if (_inside) UpdateGraph(PointToClient(Cursor.Position));
        }
        catch (Exception ex)
        {
            Utils.CrashLog.Write("StatsLabel.UpdateSample", ex);
        }
    }

    private void MeasureSegments()
    {
        using var surface = IsHandleCreated ? CreateGraphics() : null;
        int WidthOf(string text) => surface is null
            ? TextRenderer.MeasureText(text, Font, Size.Empty, TextFlags).Width
            : TextRenderer.MeasureText(surface, text, Font, Size.Empty, TextFlags).Width;

        // Measure internal spaces: trailing spaces alone are not measured consistently by GDI.
        int gap = WidthOf("0  0") - WidthOf("00");
        int height = LogicalToDeviceUnits(LabelHeight);
        int x = 0;
        var placed = new PlacedSegment[_segments.Length];
        for (int i = 0; i < _segments.Length; i++)
        {
            var segment = _segments[i];
            if (i > 0) x += gap;
            int width = WidthOf(segment.Text);
            placed[i] = new(segment, new Rectangle(x, 0, width, height));
            x += width;
        }

        _placed = placed;
        ClientSize = new Size(x + LogicalToDeviceUnits(16), height);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        _inside = true;
        UpdateGraph(e.Location);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _inside = false;
        _graph.Hide();
        base.OnMouseLeave(e);
    }

    private PlacedSegment? HitTest(Point point)
    {
        foreach (var segment in _placed)
            if (segment.Bounds.Contains(point)) return segment;
        return null;
    }

    private void UpdateGraph(Point point)
    {
        if (HitTest(point) is { } hit && HoverMetric.ForLabel(hit.Segment.Label) is { } metric)
            _graph.Present(this, RectangleToScreen(hit.Bounds), metric, _history);
        else
            _graph.Hide();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _graph.Dispose();
        base.Dispose(disposing);
    }

    public void SetAlwaysOnTop(bool enabled)
    {
        TopMost = enabled;
        _graph.TopMost = enabled;
        if (enabled) BringToFront();
    }

    private Point ComputeLocation()
    {
        var wa = SystemInformation.WorkingArea;
        return new Point(Math.Max(wa.Left, wa.Right - Width - LogicalToDeviceUnits(MarginRight)),
            wa.Bottom - Height - LogicalToDeviceUnits(MarginBottom));
    }
}
