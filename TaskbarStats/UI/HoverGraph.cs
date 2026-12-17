using System.Drawing.Drawing2D;
using TaskbarStats.Models;

namespace TaskbarStats.UI;

internal sealed class HoverGraph : Form
{
    private const TextFormatFlags TextFlags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter
        | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
    private HoverMetric? _metric;
    private HoverSeries? _series;
    private SystemStatsSample? _latest;
    private Rectangle _anchor;
    private int _ownerDpi;

    public HoverGraph()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        DoubleBuffered = true;
        BackColor = Color.FromArgb(26, 28, 33);
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
            return cp;
        }
    }

    public void Present(Form owner, Rectangle anchor, HoverMetric metric, StatsHistory history)
    {
        if (history.Latest is not { } latest)
        {
            Hide();
            return;
        }

        bool metricChanged = _metric != metric;
        bool dataChanged = metricChanged || !ReferenceEquals(_latest, latest);
        if (dataChanged)
        {
            _latest = latest;
            DisplaySeries(metric, HoverSeries.Create(metric, history.Snapshot()));
        }

        if (!Visible || metricChanged || _anchor != anchor || _ownerDpi != owner.DeviceDpi)
        {
            _anchor = anchor;
            _ownerDpi = owner.DeviceDpi;
            var area = Screen.FromRectangle(anchor).WorkingArea;
            Bounds = Place(anchor, area,
                owner.LogicalToDeviceUnits(new Size(208, metric.IsNetwork ? 124 : 104)),
                owner.LogicalToDeviceUnits(6));
        }

        if (!Visible) Show(owner);
        if (dataChanged) Invalidate();
    }

    internal void DisplaySeries(HoverMetric metric, HoverSeries series)
    {
        _metric = metric;
        _series = series;
        AccessibleName = $"{metric.Label}: {metric.Format(series.Latest)}";
    }

    internal static Rectangle Place(Rectangle anchor, Rectangle area, Size preferred, int gap)
    {
        int width = Math.Min(preferred.Width, area.Width);
        int height = Math.Min(preferred.Height, area.Height);
        int left = Math.Clamp(anchor.Left + (anchor.Width - width) / 2, area.Left, area.Right - width);
        int top = anchor.Top - gap - height;
        if (top < area.Top)
        {
            int below = anchor.Bottom + gap;
            if (below + height <= area.Bottom || area.Bottom - below > anchor.Top - area.Top)
                top = below;
        }

        return new Rectangle(left, Math.Clamp(top, area.Top, area.Bottom - height), width, height);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_metric is not { } metric || _series is not { } series) return;

        var g = e.Graphics;
        var accent = Accent(metric.Label);
        int pad = LogicalToDeviceUnits(10);
        int right = ClientSize.Width - pad;
        int top = LogicalToDeviceUnits(30);
        int footer = metric.IsNetwork ? LogicalToDeviceUnits(19) : 0;
        int bottom = ClientSize.Height - pad - footer;
        if (right <= pad || bottom <= top) return;
        var header = new Rectangle(pad, 0, right - pad, top);
        DrawHeader(g, header, accent, metric, series);
        using var grid = new Pen(Color.FromArgb(63, 67, 76));
        g.DrawRectangle(grid, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        for (int i = 0; i <= 2; i++)
        {
            int y = top + (bottom - top) * i / 2;
            g.DrawLine(grid, pad, y, right, y);
        }

        if (series.Points.Count == 0)
        {
            TextRenderer.DrawText(g, UiText.GraphNoData, Font, Rectangle.FromLTRB(pad, top, right, bottom),
                Color.Silver, TextFlags | TextFormatFlags.HorizontalCenter);
        }
        else if (metric.IsNetwork)
        {
            var scale = new Rectangle(pad, bottom, right - pad, footer + pad);
            TextRenderer.DrawText(g, $"0\u2013{metric.Format(series.Ceiling)}", Font, scale, Color.Silver,
                TextFlags | TextFormatFlags.Right | TextFormatFlags.EndEllipsis);
        }

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var line = new Pen(accent, 1.7f * DeviceDpi / 96f) { LineJoin = LineJoin.Round };
        using var dot = new SolidBrush(accent);
        PointF previous = default;
        for (int i = 0; i < series.Points.Count; i++)
        {
            var sample = series.Points[i];
            var point = new PointF(right - (float)(sample.AgeSeconds / HoverSeries.WindowSeconds) * (right - pad),
                bottom - (float)Math.Clamp(sample.Value / series.Ceiling, 0, 1) * (bottom - top));
            if (i > 0 && sample.Continues) g.DrawLine(line, previous, point);
            bool current = i == series.Points.Count - 1 && sample.AgeSeconds == 0 && series.Latest.HasValue;
            bool isolated = !sample.Continues && (i == series.Points.Count - 1 || !series.Points[i + 1].Continues);
            if (current || isolated)
            {
                float radius = (current ? 3f : 2f) * DeviceDpi / 96f;
                g.FillEllipse(dot, point.X - radius, point.Y - radius, 2 * radius, 2 * radius);
            }

            previous = point;
        }
    }

    private void DrawHeader(Graphics g, Rectangle header, Color accent, HoverMetric metric, HoverSeries series)
    {
        string current = metric.Format(series.Latest);
        int gap = LogicalToDeviceUnits(6);
        int labelWidth = Math.Min(header.Width / 3, TextRenderer.MeasureText(g, metric.Label, Font, Size.Empty, TextFlags).Width);
        int valueWidth = Math.Min(header.Width - labelWidth - gap, TextRenderer.MeasureText(g, current, Font, Size.Empty, TextFlags).Width);
        if (valueWidth < 1) return;
        var label = new Rectangle(header.Left, header.Top, labelWidth, header.Height);
        var value = new Rectangle(header.Right - valueWidth, header.Top, valueWidth, header.Height);
        TextRenderer.DrawText(g, metric.Label, Font, label, accent, TextFlags | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, current, Font, value, Color.White, TextFlags | TextFormatFlags.Right | TextFormatFlags.EndEllipsis);
        int centerLeft = label.Right + gap;
        int centerRight = value.Left - gap;
        if (centerRight > centerLeft)
            TextRenderer.DrawText(g, UiText.LastMinute, Font,
                Rectangle.FromLTRB(centerLeft, header.Top, centerRight, header.Bottom), Color.Silver,
                TextFlags | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
    }

    private static Color Accent(string label) => label switch
    {
        "CPU" => Color.FromArgb(98, 190, 255),
        "RAM" => Color.FromArgb(213, 156, 255),
        "GPU" => Color.FromArgb(140, 222, 151),
        "VRAM" => Color.FromArgb(255, 191, 115),
        StatsFormatter.LanLabel => Color.FromArgb(109, 212, 207),
        StatsFormatter.WifiLabel => Color.FromArgb(151, 202, 255),
        _ => Color.FromArgb(232, 200, 135),
    };
}
