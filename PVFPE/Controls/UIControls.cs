using PVFPE.Models;

namespace PVFPE.Controls;

// ── Gauge Control ─────────────────────────────────────────────────────────────
public class GaugeControl : Control
{
    public double Value { get; set; } = 0;       // 0–100
    public string CenterLabel { get; set; } = "";
    public Color GaugeColor { get; set; } = Color.FromArgb(0, 212, 255);

    public GaugeControl() { DoubleBuffered = true; Size = new Size(180, 110); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var bg = BackColor;

        var rect = new Rectangle(10, 10, Width - 20, (Width - 20));
        // Background arc
        using var bgPen = new Pen(Color.FromArgb(40, 60, 100), 14);
        g.DrawArc(bgPen, rect, 180, 180);

        // Value arc
        float sweep = (float)(Value / 100.0 * 180);
        var valueColor = Value >= 70 ? Color.FromArgb(0, 220, 130)
                       : Value >= 45 ? Color.FromArgb(255, 180, 0)
                       : Color.FromArgb(255, 60, 80);
        using var valPen = new Pen(valueColor, 14) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
        if (sweep > 0) g.DrawArc(valPen, rect, 180, sweep);

        // Value text — sized to the control so it doesn't crowd smaller gauges
        float valueFontSize = Height < 100 ? 15f : 18f;
        using var boldFont = new Font("Segoe UI", valueFontSize, FontStyle.Bold);
        using var subFont  = new Font("Segoe UI", 8f);
        string valStr = $"{Value:F0}";
        var valSize = g.MeasureString(valStr, boldFont);

        // Stack value + label from the bottom using their *measured* heights (not
        // guessed pixel offsets) so they never overlap, regardless of gauge size or font.
        var subSize = string.IsNullOrEmpty(CenterLabel) ? SizeF.Empty : g.MeasureString(CenterLabel, subFont);
        float bottomPad = 4f, gap = 2f;
        float subY = Height - bottomPad - subSize.Height;
        float valY = subY - gap - valSize.Height;

        g.DrawString(valStr, boldFont, new SolidBrush(valueColor), (Width - valSize.Width) / 2, valY);
        if (!string.IsNullOrEmpty(CenterLabel))
            g.DrawString(CenterLabel, subFont, new SolidBrush(Color.FromArgb(130, 160, 200)), (Width - subSize.Width) / 2, subY);
    }
}

// ── Mini Bar Chart ─────────────────────────────────────────────────────────────
public class BarChartControl : Control
{
    public List<(string label, double value, Color color)> Bars { get; set; } = new();
    public string Title { get; set; } = "";
    public double MaxValue { get; set; } = 100;

    public BarChartControl() { DoubleBuffered = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (!string.IsNullOrEmpty(Title))
        {
            using var tf = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.DrawString(Title, tf, new SolidBrush(Color.FromArgb(180, 210, 240)), 4, 4);
        }

        if (!Bars.Any()) return;
        int titleH = string.IsNullOrEmpty(Title) ? 0 : 24;
        int availH = Height - titleH - 30;
        int barW   = (Width - 20) / Bars.Count;
        int x      = 10;

        foreach (var (label, value, color) in Bars)
        {
            double ratio = MaxValue > 0 ? value / MaxValue : 0;
            int barH = (int)(ratio * availH);
            int top  = titleH + availH - barH;

            // Bar
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, x + 4, top, barW - 10, barH);

            // Value
            using var vf = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            g.DrawString($"{value:F0}", vf, new SolidBrush(Color.White),
                x + 4, top - 18);

            // Label
            using var lf = new Font("Segoe UI", 7f);
            var labelSz = g.MeasureString(label, lf);
            g.DrawString(label, lf, new SolidBrush(Color.FromArgb(130, 160, 200)),
                x + 4 + (barW - 10 - labelSz.Width) / 2, Height - 18);

            x += barW;
        }
    }
}

// ── Heatmap Cell ─────────────────────────────────────────────────────────────
public class RiskHeatmapControl : Control
{
    public List<RiskItem> Risks { get; set; } = new();

    public RiskHeatmapControl() { DoubleBuffered = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (!Risks.Any()) return;

        int rowH = (Height - 30) / Math.Max(1, Risks.Count);
        int y = 28;

        // Headers
        using var hf = new Font("Segoe UI", 8f, FontStyle.Bold);
        g.DrawString("Risk Item", hf, new SolidBrush(Color.FromArgb(130,160,200)), 8, 6);
        g.DrawString("Probability", hf, new SolidBrush(Color.FromArgb(130,160,200)), Width - 260, 6);
        g.DrawString("Impact", hf, new SolidBrush(Color.FromArgb(130,160,200)), Width - 160, 6);
        g.DrawString("Level", hf, new SolidBrush(Color.FromArgb(130,160,200)), Width - 80, 6);

        foreach (var risk in Risks.Take(8))
        {
            var (bg, fg) = RiskColor(risk.Level);

            // Row background
            using var rowBrush = new SolidBrush(Color.FromArgb(25, 35, 65));
            g.FillRectangle(rowBrush, 4, y - 2, Width - 8, rowH - 2);

            using var rf = new Font("Segoe UI", 8f);
            g.DrawString($"{risk.Category}: {risk.Name}", rf, new SolidBrush(Color.FromArgb(210,230,255)), 8, y + 2);

            // Probability bar
            int probW = (int)(risk.Probability * 80);
            g.FillRectangle(new SolidBrush(Color.FromArgb(40,60,100)), Width - 260, y + 4, 80, 10);
            g.FillRectangle(new SolidBrush(OrangeColor(risk.Probability)), Width - 260, y + 4, probW, 10);

            // Impact bar
            int impW = (int)(risk.Impact * 80);
            g.FillRectangle(new SolidBrush(Color.FromArgb(40,60,100)), Width - 160, y + 4, 80, 10);
            g.FillRectangle(new SolidBrush(RedColor(risk.Impact)), Width - 160, y + 4, impW, 10);

            // Level badge
            using var brf = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            g.FillRectangle(new SolidBrush(bg), Width - 82, y + 1, 74, 16);
            g.DrawString(risk.Level.ToString().ToUpper(), brf, new SolidBrush(fg), Width - 80, y + 2);

            y += rowH;
        }
    }

    private static (Color bg, Color fg) RiskColor(RiskLevel level) => level switch
    {
        RiskLevel.Critical => (Color.FromArgb(120, 20, 30), Color.FromArgb(255, 100, 110)),
        RiskLevel.High     => (Color.FromArgb(100, 50, 10), Color.FromArgb(255, 160, 40)),
        RiskLevel.Medium   => (Color.FromArgb(80, 70, 10), Color.FromArgb(240, 210, 40)),
        _                  => (Color.FromArgb(10, 80, 40), Color.FromArgb(60, 220, 130)),
    };

    private static Color OrangeColor(double v) =>
        Color.FromArgb((int)(v * 255), (int)((1 - v) * 200), 0);

    private static Color RedColor(double v) =>
        Color.FromArgb((int)(v * 255), (int)((1 - v * 0.8) * 60), (int)((1-v) * 60));
}

// ── Distribution Histogram ─────────────────────────────────────────────────────
public class HistogramControl : Control
{
    public List<double> Data { get; set; } = new();
    public string XLabel { get; set; } = "";
    public Color BarColor { get; set; } = Color.FromArgb(0, 212, 255);
    public string Title { get; set; } = "";

    public HistogramControl() { DoubleBuffered = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (!Data.Any()) return;
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Title
        if (!string.IsNullOrEmpty(Title))
        {
            using var tf = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.DrawString(Title, tf, new SolidBrush(Color.FromArgb(180,210,240)), 6, 4);
        }

        // Bucket into 16 bins
        int bins = 16;
        double min = Data.Min(), max = Data.Max();
        if (max - min < 0.001) return;

        var counts = new int[bins];
        foreach (var v in Data)
        {
            int idx = (int)((v - min) / (max - min) * (bins - 1));
            counts[Math.Max(0, Math.Min(bins - 1, idx))]++;
        }

        int maxCount = counts.Max();
        int chartTop = 22, chartBot = Height - 24;
        int availH = chartBot - chartTop;
        int bw = (Width - 20) / bins;

        for (int i = 0; i < bins; i++)
        {
            int bh = maxCount > 0 ? (int)((double)counts[i] / maxCount * availH) : 0;
            int bx = 10 + i * bw;
            int by = chartBot - bh;

            var alpha = (int)(80 + 175.0 * counts[i] / (maxCount + 1));
            using var brush = new SolidBrush(Color.FromArgb(alpha, BarColor));
            g.FillRectangle(brush, bx + 1, by, bw - 2, bh);
        }

        // Axis labels
        using var lf = new Font("Segoe UI", 7.5f);
        g.DrawString($"{min:N0}", lf, new SolidBrush(Color.FromArgb(100,140,180)), 10, chartBot + 4);
        g.DrawString($"{max:N0}", lf, new SolidBrush(Color.FromArgb(100,140,180)), Width - 46, chartBot + 4);
        if (!string.IsNullOrEmpty(XLabel))
            g.DrawString(XLabel, lf, new SolidBrush(Color.FromArgb(100,140,180)), Width / 2 - 20, chartBot + 4);
    }
}

// ── Radar / Spider Chart ──────────────────────────────────────────────────────
public class RadarControl : Control
{
    public List<(string label, double value)> Axes { get; set; } = new();
    public Color FillColor { get; set; } = Color.FromArgb(80, 0, 212, 255);
    public Color LineColor { get; set; } = Color.FromArgb(0, 212, 255);

    public RadarControl() { DoubleBuffered = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Axes.Count < 3) return;
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var cx = Width / 2f;
        var cy = Height / 2f;
        float r = Math.Min(cx, cy) - 30;
        int n = Axes.Count;

        // Grid rings
        for (int ring = 1; ring <= 4; ring++)
        {
            float rr = r * ring / 4f;
            var pts = GetPolygonPoints(cx, cy, rr, n, -Math.PI / 2);
            using var gp = new Pen(Color.FromArgb(30, 80, 130), 0.5f);
            g.DrawPolygon(gp, pts);
        }

        // Axes
        using var axPen = new Pen(Color.FromArgb(40, 70, 110), 0.5f);
        for (int i = 0; i < n; i++)
        {
            double angle = -Math.PI / 2 + i * 2 * Math.PI / n;
            var pt = new PointF(cx + r * (float)Math.Cos(angle), cy + r * (float)Math.Sin(angle));
            g.DrawLine(axPen, cx, cy, pt.X, pt.Y);
        }

        // Data polygon
        var dataPts = new PointF[n];
        for (int i = 0; i < n; i++)
        {
            double angle = -Math.PI / 2 + i * 2 * Math.PI / n;
            float len = r * (float)(Axes[i].value / 100.0);
            dataPts[i] = new PointF(cx + len * (float)Math.Cos(angle), cy + len * (float)Math.Sin(angle));
        }
        using var fill = new SolidBrush(FillColor);
        g.FillPolygon(fill, dataPts);
        using var line = new Pen(LineColor, 2);
        g.DrawPolygon(line, dataPts);

        // Dot + Labels
        using var dotBrush = new SolidBrush(LineColor);
        using var lf = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        for (int i = 0; i < n; i++)
        {
            g.FillEllipse(dotBrush, dataPts[i].X - 3, dataPts[i].Y - 3, 6, 6);

            double angle = -Math.PI / 2 + i * 2 * Math.PI / n;
            float lx = cx + (r + 20) * (float)Math.Cos(angle);
            float ly = cy + (r + 20) * (float)Math.Sin(angle);
            var sz = g.MeasureString(Axes[i].label, lf);
            g.DrawString(Axes[i].label, lf, new SolidBrush(Color.FromArgb(160, 190, 230)), lx - sz.Width / 2, ly - sz.Height / 2);
        }
    }

    private static PointF[] GetPolygonPoints(float cx, float cy, float r, int n, double startAngle)
    {
        var pts = new PointF[n];
        for (int i = 0; i < n; i++)
        {
            double a = startAngle + i * 2 * Math.PI / n;
            pts[i] = new PointF(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
        }
        return pts;
    }
}

// ── UI Helpers ─────────────────────────────────────────────────────────────────
public static class UI
{
    public static readonly Color PageBg   = Color.FromArgb(15, 22, 45);
    public static readonly Color CardBg   = Color.FromArgb(22, 32, 60);
    public static readonly Color CardBord = Color.FromArgb(40, 60, 100);
    public static readonly Color TextPri  = Color.FromArgb(220, 235, 255);
    public static readonly Color TextSub  = Color.FromArgb(130, 160, 200);
    public static readonly Color Cyan     = Color.FromArgb(0, 212, 255);
    public static readonly Color Gold     = Color.FromArgb(255, 180, 0);
    public static readonly Color Green    = Color.FromArgb(0, 220, 130);
    public static readonly Color Red      = Color.FromArgb(255, 60, 80);
    public static readonly Color Orange   = Color.FromArgb(255, 140, 0);

    public static Panel Card(int x, int y, int w, int h, string? title = null)
    {
        var card = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = CardBg
        };
        card.Paint += (s, e) =>
        {
            e.Graphics.DrawRectangle(new Pen(CardBord, 1), 0, 0, card.Width - 1, card.Height - 1);
            if (!string.IsNullOrEmpty(title))
                e.Graphics.DrawLine(new Pen(Color.FromArgb(0, 212, 255, 80)), 0, 32, card.Width, 32);
        };
        if (!string.IsNullOrEmpty(title))
            card.Controls.Add(Lbl(title, 12, 8, bold: true, color: Cyan, fontSize: 9.5f));
        return card;
    }

    public static Label Lbl(string text, int x, int y, bool bold = false,
        Color? color = null, float fontSize = 9f, int maxW = 0)
    {
        var l = new Label
        {
            Text = text,
            Font = new Font("Segoe UI", fontSize, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = color ?? TextPri,
            AutoSize = maxW == 0,
            BackColor = Color.Transparent,
            Location = new Point(x, y)
        };
        if (maxW > 0) l.MaximumSize = new Size(maxW, 0);
        return l;
    }

    public static Button Btn(string text, int x, int y, Color? bg = null, int w = 120, int h = 34)
    {
        var b = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = bg ?? Cyan,
            ForeColor = bg == null ? Color.FromArgb(10, 15, 30) : Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    public static Color ScoreColor(double score)
        => score >= 70 ? Green : score >= 50 ? Gold : score >= 35 ? Orange : Red;

    public static Color RiskLevelColor(RiskLevel level) => level switch
    {
        RiskLevel.Low      => Green,
        RiskLevel.Medium   => Gold,
        RiskLevel.High     => Orange,
        RiskLevel.Critical => Red,
        _ => TextSub
    };

    public static Panel ScrollPanel(DockStyle dock = DockStyle.Fill)
        => new Panel { Dock = dock, AutoScroll = true, BackColor = PageBg };
}
