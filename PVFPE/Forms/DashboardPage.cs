using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class DashboardPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;

    public DashboardPage(DataService data, MainForm main)
    {
        AutoScaleMode = AutoScaleMode.None;
        _data = data; _main = main;
        BackColor = UI.PageBg;
        BuildUI();
    }

    private void BuildUI()
    {
        var scroll = UI.ScrollPanel();
        var projects = _data.GetProjects();

        int y = 20;

        // Page title
        scroll.Controls.Add(UI.Lbl("AI Investment Intelligence Dashboard", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 36;
        scroll.Controls.Add(UI.Lbl("Pre-Investment Feasibility  |  Live Project Risk Monitoring  |  Monte Carlo Analysis", 20, y, color: UI.TextSub)); y += 40;

        // ── KPI Row ────────────────────────────────────────────────────────────
        var kpiData = new[]
        {
            ("🗂", "Total Projects",     projects.Count.ToString(),                                     UI.Cyan),
            ("✅", "GO Projects",        projects.Count(p => { var r = _data.GetLatestResult(p.Id); return r != null && r.ViabilityScore >= 65; }).ToString(), UI.Green),
            ("⚠",  "Caution",           projects.Count(p => { var r = _data.GetLatestResult(p.Id); return r != null && r.ViabilityScore >= 40 && r.ViabilityScore < 65; }).ToString(), UI.Gold),
            ("🔴", "No-Go",             projects.Count(p => { var r = _data.GetLatestResult(p.Id); return r != null && r.ViabilityScore < 40; }).ToString(),  UI.Red),
            ("📡", "Live Monitored",    projects.Count(p => p.Status == ProjectStatus.InProgress).ToString(),          UI.Orange),
        };

        int kx = 20;
        foreach (var (icon, label, val, color) in kpiData)
        {
            var card = UI.Card(kx, y, 190, 88);
            // Fixed-size icon box: emoji/symbol glyphs render at wildly different widths
            // depending on font fallback, so AutoSize can't be trusted here — a wide glyph
            // (e.g. the "No-Go" circle) would otherwise collide with the value next to it.
            var iconLbl = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 18f),
                ForeColor = UI.TextPri,
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(8, 6),
                Size = new Size(40, 40)
            };
            card.Controls.Add(iconLbl);
            card.Controls.Add(UI.Lbl(val, 64, 8, bold: true, color: color, fontSize: 22f));
            card.Controls.Add(UI.Lbl(label, 12, 62, color: UI.TextSub));
            scroll.Controls.Add(card);
            kx += 200;
        }
        y += 108;

        // ── Project Cards Grid ────────────────────────────────────────────────
        scroll.Controls.Add(UI.Lbl("Project Portfolio Overview", 20, y, bold: true, color: UI.TextPri, fontSize: 12f)); y += 32;

        int px = 20;
        foreach (var project in projects)
        {
            var result = _data.GetLatestResult(project.Id);
            var card   = CreateProjectCard(project, result);
            card.Location = new Point(px, y);
            scroll.Controls.Add(card);
            px += 335;
            if (px > 1050) { px = 20; y += 195; }
        }
        y += 210;

        // ── Recommendations banner ────────────────────────────────────────────
        var allResults = projects.Select(p => _data.GetLatestResult(p.Id)).Where(r => r != null).ToList();
        if (allResults.Any())
        {
            scroll.Controls.Add(UI.Lbl("🧠  AI Insights Across Portfolio", 20, y, bold: true, color: UI.Gold, fontSize: 12f)); y += 30;
            var insights = new[]
            {
                $"Avg Viability Score across portfolio: {allResults.Average(r => r!.ViabilityScore):F1}/100",
                $"Highest risk project: {projects.OrderBy(p => _data.GetLatestResult(p.Id)?.ViabilityScore ?? 100).FirstOrDefault()?.Name ?? "N/A"}",
                $"Projects at Critical risk: {allResults.Count(r => r!.OverallRisk == RiskLevel.Critical)}",
                $"Combined estimated cost: ₹{projects.Sum(p => p.EstimatedCost):N0} L",
            };
            int iy = y;
            foreach (var insight in insights)
            {
                var insCard = UI.Card(20, iy, 960, 32);
                insCard.Controls.Add(UI.Lbl("►  " + insight, 12, 8, color: UI.TextPri));
                scroll.Controls.Add(insCard);
                iy += 38;
            }
            y = iy + 20;
        }

        scroll.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }

    private Panel CreateProjectCard(ProjectInput p, AnalysisResult? r)
    {
        // Truncate long names so the title never runs into the mode badge at x=248
        var displayName = p.Name.Length > 26 ? p.Name[..26] + "…" : p.Name;
        var card = UI.Card(0, 0, 320, 180, displayName);
        if (r == null) { card.Controls.Add(UI.Lbl("Not analyzed yet", 12, 40, color: UI.TextSub)); return card; }

        var scoreColor = UI.ScoreColor(r.ViabilityScore);

        // Viability gauge (small)
        var gauge = new GaugeControl
        {
            Location = new Point(10, 36),
            Size = new Size(100, 80),
            Value = r.ViabilityScore,
            CenterLabel = "Viability",
            BackColor = UI.CardBg
        };

        card.Controls.Add(gauge);
        card.Controls.Add(UI.Lbl($"Success: {r.SuccessProbability:F0}%",        120, 38, color: UI.Green, fontSize: 9f));
        card.Controls.Add(UI.Lbl($"Cost Overrun: +{r.EstimatedCostOverrunPercent:F0}%",  120, 58, color: UI.Orange, fontSize: 9f));
        card.Controls.Add(UI.Lbl($"Delay Risk: +{r.EstimatedDelayPercent:F0}%",  120, 78, color: UI.Gold, fontSize: 9f));
        card.Controls.Add(UI.Lbl($"Risk: {r.OverallRisk}", 120, 98, color: UI.RiskLevelColor(r.OverallRisk), bold: true));

        // Verdict strip
        var verdictPanel = new Panel
        {
            Location = new Point(0, 148),
            Size = new Size(320, 32),
            BackColor = r.ViabilityScore >= 65 ? Color.FromArgb(15, 60, 35)
                      : r.ViabilityScore >= 45 ? Color.FromArgb(60, 45, 10)
                      : Color.FromArgb(60, 15, 20)
        };
        verdictPanel.Controls.Add(UI.Lbl(r.Verdict.Split('—')[0].Trim(), 8, 8, bold: true,
            color: UI.ScoreColor(r.ViabilityScore), fontSize: 8.5f));
        card.Controls.Add(verdictPanel);

        // Mode badge
        var modeBadge = new Label
        {
            Text = p.Status == ProjectStatus.InProgress ? "LIVE" : "PRE-INV",
            Font = new Font("Segoe UI", 7f, FontStyle.Bold),
            ForeColor = p.Status == ProjectStatus.InProgress ? UI.Green : UI.Cyan,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(248, 10)
        };
        card.Controls.Add(modeBadge);

        // Click to go to results
        card.Cursor = Cursors.Hand;
        card.Click += (s, e) => _main.Navigate(new ResultDetailPage(p, r, _data));

        return card;
    }
}
