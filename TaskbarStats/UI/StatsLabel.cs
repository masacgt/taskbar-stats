using TaskbarStats.Models;

namespace TaskbarStats.UI;

/// <summary>
/// タスクバー上の右端に使用率を表示する小さな常時ラベル。
/// 非アクティブ + ツールウィンドウなのでタスクバー/Alt-Tabに出ない。
/// </summary>
public sealed class StatsLabel : Form
{
    private const int WsExNoActivate = 0x08000000;
    private const int WsExToolWindow = 0x00000080;

    private const int MarginRight = 12;
    private const int MarginBottom = 6;
    private const int LabelHeight = 22;
    private const int PaddingLeft = 8;
    private const int PaddingRight = 8;

    private string _text = "CPU  --%  RAM  --%  GPU  --%  VRAM  --%  LAN  --Mbps  WIFI --Mbps";

    private readonly StatsHistory _history;
    private readonly HoverGraph _graph = new();
    private Rectangle _cpuBounds;
    private Rectangle _ramBounds;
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
        Text = _text;
        Size = Measure(_text);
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

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        TextRenderer.DrawText(
            e.Graphics,
            _text,
            Font,
            ClientRectangle,
            ForeColor,
            TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter);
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
            string text = StatsFormatter.BuildSummary(sample, labels);
            _text = text;
            Text = text;
            Size = Measure(_text);
            Location = ComputeLocation();
            _cpuBounds = MetricBounds("CPU", sample);
            _ramBounds = MetricBounds("RAM", sample);
            Invalidate();
            if (_inside) UpdateGraph(PointToClient(Cursor.Position));
        }
        catch (Exception ex)
        {
            Utils.CrashLog.Write("StatsLabel.UpdateSample", ex);
        }
    }

    private Rectangle MetricBounds(string metric, SystemStatsSample sample)
    {
        // Include the leading separator in the search so RAM cannot match VRAM.
        int start = 0;
        if (!_text.StartsWith(metric + " ", StringComparison.Ordinal))
        {
            int separator = _text.IndexOf("  " + metric + " ", StringComparison.Ordinal);
            if (separator < 0) return Rectangle.Empty;
            start = separator + 2;
        }
        int end = start + metric.Length + 1 + StatsFormatter.FormatValue(sample, metric).Length;
        return Rectangle.FromLTRB(TextWidth(_text[..start]), 0, TextWidth(_text[..end]), ClientSize.Height);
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

    private void UpdateGraph(Point point)
    {
        bool cpu = _cpuBounds.Contains(point);
        if (!cpu && !_ramBounds.Contains(point))
        {
            _graph.Hide();
            return;
        }

        _graph.Present(this, RectangleToScreen(cpu ? _cpuBounds : _ramBounds), cpu, _history);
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
        if (enabled)
        {
            BringToFront();
        }
    }

    private Point ComputeLocation()
    {
        var wa = SystemInformation.WorkingArea;
        return new Point(wa.Right - Width - MarginRight, wa.Bottom - LabelHeight - MarginBottom);
    }

    private int TextWidth(string text) =>
        TextRenderer.MeasureText(text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;

    private Size Measure(string text) => new(TextWidth(text) + PaddingLeft + PaddingRight, LabelHeight);
}
