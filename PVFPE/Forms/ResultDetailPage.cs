using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class ResultDetailPage : UserControl
{
    private readonly ProjectInput _proj;
    private readonly AnalysisResult _result;
    private readonly DataService _data;

    public ResultDetailPage(ProjectInput proj, AnalysisResult result, DataService data)
    {
        AutoScaleMode = AutoScaleMode.None;
        _proj = proj; _result = result; _data = data;
        BackColor = UI.PageBg;
        BuildUI();
    }

    private void BuildUI()
    {
        var scroll = UI.ScrollPanel();
        int y = 16;

        // ── Header ────────────────────────────────────────────────────────────
        scroll.Controls.Add(UI.Lbl($"Analysis Report: {_proj.Name}", 16, y, bold: true, color: UI.Cyan, fontSize: 16f)); y += 32;
        scroll.Controls.Add(UI.Lbl($"{_proj.Industry}  •  {_proj.Status}  •  Analyzed {_result.GeneratedAt:MMM d, HH:mm}", 16, y, color: UI.TextSub)); y += 36;

        // ── Verdict banner ────────────────────────────────────────────────────
        var verdictColor = UI.ScoreColor(_result.ViabilityScore);
        var verdBg = new Panel { Location = new Point(16, y), Size = new Size(1180, 50), BackColor = Color.FromArgb(15, 30, 55) };
        verdBg.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(verdictColor, 2), 0, 0, verdBg.Width - 1, verdBg.Height - 1);
        verdBg.Controls.Add(UI.Lbl($"  AI Verdict:  {_result.Verdict}", 12, 14, bold: true, color: verdictColor, fontSize: 11f));
        scroll.Controls.Add(verdBg); y += 64;

        // ── Core Scores Row ───────────────────────────────────────────────────
        var g1 = new GaugeControl { Location = new Point(16, y), Size = new Size(170, 120), Value = _result.ViabilityScore, CenterLabel = "Viability", BackColor = UI.CardBg };
        var g2 = new GaugeControl { Location = new Point(196, y), Size = new Size(170, 120), Value = _result.SuccessProbability, CenterLabel = "Success %", BackColor = UI.CardBg };

        var scoreCards = new[]
        {
            ("Cost Overrun",      $"+{_result.EstimatedCostOverrunPercent:F1}%",  UI.Orange, 376),
            ("Schedule Delay",    $"+{_result.EstimatedDelayPercent:F1}%",         UI.Gold,   510),
            ("Break-Even",        $"{_result.BreakEvenMonth:F0} months",           UI.Cyan,   644),
            ("Overall Risk",      _result.OverallRisk.ToString(),                  UI.RiskLevelColor(_result.OverallRisk), 778),
        };

        scroll.Controls.AddRange(new Control[] { g1, g2 });

        foreach (var (label, value, color, x) in scoreCards)
        {
            var card = UI.Card(x, y, 128, 120);
            card.Controls.Add(UI.Lbl(value, 12, 36, bold: true, color: color, fontSize: 18f));
            card.Controls.Add(UI.Lbl(label, 12, 80, color: UI.TextSub));
            scroll.Controls.Add(card);
        }

        // NPV cards
        var npvCard = UI.Card(916, y, 290, 120, "NPV Forecast (₹ Lakhs)");
        npvCard.Controls.Add(UI.Lbl($"Pessimistic: ₹{_result.NPVLow:N0}L", 12, 38, color: _result.NPVLow < 0 ? UI.Red : UI.Green));
        npvCard.Controls.Add(UI.Lbl($"Base Case:   ₹{_result.NPVMid:N0}L", 12, 60, color: _result.NPVMid < 0 ? UI.Red : UI.Cyan));
        npvCard.Controls.Add(UI.Lbl($"Optimistic:  ₹{_result.NPVHigh:N0}L", 12, 82, color: _result.NPVHigh < 0 ? UI.Red : UI.Green));
        scroll.Controls.Add(npvCard);

        y += 138;

        // ── DNA Radar ─────────────────────────────────────────────────────────
        var dnaCard = UI.Card(16, y, 330, 290, "🧬  Project DNA Fingerprint");
        var radar = new RadarControl
        {
            Location = new Point(10, 38),
            Size = new Size(310, 240),
            BackColor = UI.CardBg,
            Axes = new List<(string, double)>
            {
                ("Complexity",     _result.DNA.ComplexityIndex),
                ("Financial",      _result.DNA.FinancialAggressiveness),
                ("Resource",       _result.DNA.ResourceIntensity),
                ("Vendor Dep.",    _result.DNA.VendorDependencyRatio),
                ("Fragility",      _result.DNA.RiskFragilityIndex),
                ("Org Stress",     _result.DNA.OrganizationalStress),
            }
        };
        dnaCard.Controls.Add(radar);
        scroll.Controls.Add(dnaCard);

        // ── Risk Heatmap ──────────────────────────────────────────────────────
        var heatCard = UI.Card(356, y, 860, 290, "🔥  Risk Heatmap");
        var heatmap = new RiskHeatmapControl
        {
            Location = new Point(8, 36),
            Size = new Size(840, 244),
            BackColor = UI.CardBg,
            Risks = _result.RiskItems
        };
        heatCard.Controls.Add(heatmap);
        scroll.Controls.Add(heatCard);
        y += 308;

        // ── Monte Carlo ───────────────────────────────────────────────────────
        var mcCard = UI.Card(16, y, 580, 260, $"🎲  Monte Carlo Simulation ({_result.MonteCarlo.Simulations} runs)");

        var costHist = new HistogramControl
        {
            Location = new Point(10, 40),
            Size = new Size(270, 200),
            Data = _result.MonteCarlo.CostDistribution,
            BarColor = UI.Orange,
            Title = "Final Cost Distribution",
            BackColor = UI.CardBg,
            XLabel = "₹ Lakhs"
        };
        var timeHist = new HistogramControl
        {
            Location = new Point(296, 40),
            Size = new Size(270, 200),
            Data = _result.MonteCarlo.TimeDistribution,
            BarColor = UI.Cyan,
            Title = "Completion Time Distribution",
            BackColor = UI.CardBg,
            XLabel = "Days"
        };
        mcCard.Controls.AddRange(new Control[] { costHist, timeHist });

        // Percentile table
        var mcTable = UI.Card(606, y, 614, 260, "📊  Percentile Analysis");
        var rows = new[]
        {
            ("", "Cost (₹L)", "Time (Days)", "ROI %"),
            ("P10 (Best)",  $"₹{_result.MonteCarlo.P10FinalCost:N0}",  $"{_result.MonteCarlo.P10CompletionDays:N0}d", $"{_result.MonteCarlo.P10ROI:F1}%"),
            ("P50 (Likely)", $"₹{_result.MonteCarlo.P50FinalCost:N0}", $"{_result.MonteCarlo.P50CompletionDays:N0}d", $"{_result.MonteCarlo.P50ROI:F1}%"),
            ("P90 (Worst)", $"₹{_result.MonteCarlo.P90FinalCost:N0}",  $"{_result.MonteCarlo.P90CompletionDays:N0}d", $"{_result.MonteCarlo.P90ROI:F1}%"),
        };
        int ry = 36;
        bool header = true;
        foreach (var (c1, c2, c3, c4) in rows)
        {
            bool isHeader = header; header = false;
            var col = isHeader ? UI.TextSub : UI.TextPri;
            var bold = isHeader;
            mcTable.Controls.AddRange(new[]
            {
                UI.Lbl(c1, 10, ry,  bold: bold, color: col),
                UI.Lbl(c2, 140, ry, bold: bold, color: isHeader ? col : UI.Orange),
                UI.Lbl(c3, 290, ry, bold: bold, color: isHeader ? col : UI.Cyan),
                UI.Lbl(c4, 430, ry, bold: bold, color: isHeader ? col : double.TryParse(c4.TrimEnd('%'), out var roi) && roi >= 0 ? UI.Green : UI.Red),
            });
            ry += 38;
        }

        scroll.Controls.AddRange(new Control[] { mcCard, mcTable });
        y += 278;

        // ── Historical Pattern ────────────────────────────────────────────────
        var histCard = UI.Card(16, y, 560, 130, "📚  Historical Pattern Match");
        var pat = _result.Pattern;
        histCard.Controls.Add(UI.Lbl(pat.MatchDescription, 12, 38, color: UI.TextSub, maxW: 530));
        histCard.Controls.Add(UI.Lbl($"Avg Delay Rate: {pat.AvgDelayRate:F0}%", 12, 86, color: UI.Gold));
        histCard.Controls.Add(UI.Lbl($"Avg Cost Overrun: {pat.AvgCostOverrunRate:F0}%", 200, 86, color: UI.Orange));
        histCard.Controls.Add(UI.Lbl($"Avg Success Rate: {pat.AvgSuccessRate:F0}%", 400, 86, color: UI.Green));
        scroll.Controls.Add(histCard);

        // ── Dependency Graph ──────────────────────────────────────────────────
        var depCard = UI.Card(586, y, 645, 130, "🕸  Dependency Risk Graph");
        int dx = 12; int dy2 = 38;
        foreach (var node in _result.DependencyGraph.Take(5))
        {
            var fragColor = node.FragilityScore >= 80 ? UI.Red : node.FragilityScore >= 50 ? UI.Orange : UI.Green;
            depCard.Controls.Add(UI.Lbl($"{(node.IsCritical ? "🔴" : "🟢")} {node.Name}", dx, dy2, color: fragColor, fontSize: 8f));
            depCard.Controls.Add(UI.Lbl($"Fragility: {node.FragilityScore:F0}", dx, dy2 + 14, color: UI.TextSub, fontSize: 7.5f));
            dx += 125;
        }
        scroll.Controls.Add(depCard);
        y += 148;

        // ── Stress Test Summary ───────────────────────────────────────────────
        scroll.Controls.Add(UI.Lbl("🧪  Assumption Stress Testing Results", 16, y, bold: true, color: UI.TextPri, fontSize: 12f)); y += 30;

        foreach (var stress in _result.StressScenarios)
        {
            var sCard = UI.Card(16, y, 1196, 52);
            var delta = stress.ImpactDelta;
            sCard.Controls.Add(UI.Lbl(stress.Name, 12, 8, bold: true, color: UI.TextPri, fontSize: 9.5f));
            sCard.Controls.Add(UI.Lbl($"New Viability: {stress.NewViabilityScore:F1}", 380, 8, color: UI.ScoreColor(stress.NewViabilityScore)));
            sCard.Controls.Add(UI.Lbl($"Success Prob: {stress.NewSuccessProbability:F1}%", 540, 8, color: UI.Cyan));
            sCard.Controls.Add(UI.Lbl($"Impact: {delta:F1} pts", 700, 8, color: delta > -15 ? UI.Gold : UI.Red));
            sCard.Controls.Add(UI.Lbl($"Risk: {stress.ResultRisk}", 840, 8, bold: true, color: UI.RiskLevelColor(stress.ResultRisk)));
            sCard.Controls.Add(UI.Lbl(stress.Description, 12, 32, color: UI.TextSub, fontSize: 8f));
            scroll.Controls.Add(sCard);
            y += 58;
        }

        y += 16;

        // ── AI Recommendations ────────────────────────────────────────────────
        scroll.Controls.Add(UI.Lbl("🧠  AI Recommendations", 16, y, bold: true, color: UI.Gold, fontSize: 12f)); y += 30;

        foreach (var rec in _result.Recommendations)
        {
            var rCard = UI.Card(16, y, 1196, 42);
            rCard.Controls.Add(UI.Lbl(rec, 12, 11, color: UI.TextPri, maxW: 1160));
            scroll.Controls.Add(rCard);
            y += 48;
        }

        y += 30;
        scroll.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }
}
