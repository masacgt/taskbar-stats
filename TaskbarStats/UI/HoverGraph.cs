using System.Drawing.Drawing2D;
using TaskbarStats.Models;

namespace TaskbarStats.UI;

internal sealed class HoverGraph : Form
{
    private const int Seconds = 60;
    private bool _cpu;
    private IReadOnlyList<SystemStatsSample> _samples = Array.Empty<SystemStatsSample>();
    private SystemStatsSample? _latest;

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

    public void Present(Form owner, Rectangle anchor, bool cpu, StatsHistory history)
    {
        if (history.Count == 0) return;
        if (Visible && cpu == _cpu && ReferenceEquals(_latest, history.Latest)) return;
        _cpu = cpu;
        _samples = history.Snapshot();
        _latest = _samples[^1];

        var area = Screen.FromRectangle(anchor).WorkingArea;
        int width = owner.LogicalToDeviceUnits(208);
        int height = owner.LogicalToDeviceUnits(104);
        int gap = owner.LogicalToDeviceUnits(6);
        int left = Math.Clamp(anchor.Left + (anchor.Width - width) / 2, area.Left, Math.Max(area.Left, area.Right - width));
        int top = anchor.Top - gap - height;
        if (top < area.Top) top = anchor.Bottom + gap;
        Bounds = new Rectangle(left, top, width, height);
        if (!Visible) Show(owner);
        Invalidate();
    }

    private double Value(SystemStatsSample sample) => _cpu ? sample.CpuPercent : sample.RamPercent;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_latest == null) return;
        var g = e.Graphics;
        var accent = _cpu ? Color.FromArgb(98, 190, 255) : Color.FromArgb(213, 156, 255);
        int pad = LogicalToDeviceUnits(10);
        int right = ClientSize.Width - pad;
        int top = LogicalToDeviceUnits(30);
        int bottom = ClientSize.Height - pad;
        var header = new Rectangle(pad, 0, right - pad, top);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
        TextRenderer.DrawText(g, _cpu ? "CPU" : "RAM", Font, header, accent, flags);
        TextRenderer.DrawText(g, UiText.LastMinute, Font, header, Color.Silver, flags | TextFormatFlags.HorizontalCenter);
        TextRenderer.DrawText(g, $"{Value(_latest):F0}%", Font, header, Color.White, flags | TextFormatFlags.Right);

        using var grid = new Pen(Color.FromArgb(63, 67, 76));
        g.DrawRectangle(grid, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        for (int i = 0; i <= 2; i++)
        {
            int y = top + (bottom - top) * i / 2;
            g.DrawLine(grid, pad, y, right, y);
        }

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var line = new Pen(accent, 1.7f * DeviceDpi / 96f) { LineJoin = LineJoin.Round };
        using var dot = new SolidBrush(accent);
        PointF? previous = null;
        foreach (var sample in _samples)
        {
            double age = (_latest.Timestamp - sample.Timestamp).TotalSeconds;
            if (age < 0 || age > Seconds) continue;
            var point = new PointF(right - (float)(age / Seconds) * (right - pad),
                bottom - (float)Math.Clamp(Value(sample) / 100, 0, 1) * (bottom - top));
            if (previous is PointF last && point.X >= last.X && point.X - last.X < (right - pad) * 3f / Seconds)
                g.DrawLine(line, last, point);
            previous = point;
        }

        if (previous is PointF current)
        {
            float radius = 3f * DeviceDpi / 96f;
            g.FillEllipse(dot, current.X - radius, current.Y - radius, 2 * radius, 2 * radius);
        }
    }
}
