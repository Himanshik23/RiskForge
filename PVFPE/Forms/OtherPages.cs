using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

// ── Results Page ──────────────────────────────────────────────────────────────
public class ResultsPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;

    public ResultsPage(DataService data, MainForm main)
    {
        AutoScaleMode = AutoScaleMode.None;
        _data = data; _main = main;
        BackColor = UI.PageBg;
        BuildUI();
    }

    private void BuildUI()
    {
        var scroll = UI.ScrollPanel();
        int y = 20;

        scroll.Controls.Add(UI.Lbl("Analysis Results — All Projects", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 36;
        scroll.Controls.Add(UI.Lbl("Click any project to view the full detailed analysis report.", 20, y, color: UI.TextSub)); y += 44;

        var projects = _data.GetProjects();
        if (!projects.Any())
        {
            scroll.Controls.Add(UI.Lbl("No projects found. Add a project from the sidebar.", 20, y, color: UI.TextSub));
            Controls.Add(scroll);
            return;
        }

        foreach (var proj in projects.OrderByDescending(p => p.CreatedAt))
        {
            var r = _data.GetLatestResult(proj.Id);
            var card = CreateResultCard(proj, r);
            card.Location = new Point(20, y);
            scroll.Controls.Add(card);
            y += card.Height + 12;
        }

        scroll.Controls.Add(new Panel { Location = new Point(0, y + 20), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }

    private Panel CreateResultCard(ProjectInput proj, AnalysisResult? r)
    {
        var card = UI.Card(0, 0, 1180, r == null ? 70 : 130, proj.Name);
        card.Cursor = Cursors.Hand;

        if (r == null)
        {
            card.Controls.Add(UI.Lbl("Not yet analyzed. Click 'Analyze' to generate AI report.", 12, 36, color: UI.TextSub));
            var analyzeBtn = UI.Btn("🧠 Analyze", 1060, 20, UI.Cyan, w: 100);
            analyzeBtn.Click += (s, e) => _main.Navigate(new NewProjectPage(_data, _main, proj));
            card.Controls.Add(analyzeBtn);
            return card;
        }

        var gauge = new GaugeControl { Location = new Point(12, 32), Size = new Size(140, 90), Value = r.ViabilityScore, CenterLabel = "Viability", BackColor = UI.CardBg };
        card.Controls.Add(gauge);

        card.Controls.Add(UI.Lbl($"✅ Success: {r.SuccessProbability:F0}%",   164, 36, color: UI.Green));
        card.Controls.Add(UI.Lbl($"⚠ Cost Overrun: +{r.EstimatedCostOverrunPercent:F0}%", 164, 58, color: UI.Orange));
        card.Controls.Add(UI.Lbl($"📅 Delay: +{r.EstimatedDelayPercent:F0}%",  164, 80, color: UI.Gold));
        card.Controls.Add(UI.Lbl($"Risk: {r.OverallRisk}",    370, 36, bold: true, color: UI.RiskLevelColor(r.OverallRisk)));
        card.Controls.Add(UI.Lbl($"NPV: ₹{r.NPVMid:N0}L",    370, 58, color: r.NPVMid >= 0 ? UI.Green : UI.Red));
        card.Controls.Add(UI.Lbl(r.Verdict,                    560, 36, color: UI.ScoreColor(r.ViabilityScore), maxW: 560));
        card.Controls.Add(UI.Lbl($"Analyzed: {r.GeneratedAt:MMM d, HH:mm}", 560, 58, color: UI.TextSub, fontSize: 8.5f));

        var viewBtn = UI.Btn("📊 Full Report", 1050, 44, Color.FromArgb(20, 60, 120), w: 120);
        viewBtn.Click += (s, e) => _main.Navigate(new ResultDetailPage(proj, r, _data));
        card.Controls.Add(viewBtn);

        card.Click += (s, e) => _main.Navigate(new ResultDetailPage(proj, r, _data));
        return card;
    }
}

// ── History Page ──────────────────────────────────────────────────────────────
public class HistoryPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;

    public HistoryPage(DataService data, MainForm main)
    {
        AutoScaleMode = AutoScaleMode.None;
        _data = data; _main = main;
        BackColor = UI.PageBg;
        BuildUI();
    }

    private void BuildUI()
    {
        var scroll = UI.ScrollPanel();
        int y = 20;

        scroll.Controls.Add(UI.Lbl("📁  Analysis History", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 36;
        scroll.Controls.Add(UI.Lbl("Complete audit trail of all project analyses and risk assessments.", 20, y, color: UI.TextSub)); y += 44;

        var projects = _data.GetProjects();
        var results  = _data.GetResults().OrderByDescending(r => r.GeneratedAt).ToList();

        // Summary cards
        var summCard = UI.Card(20, y, 880, 80);
        summCard.Controls.Add(UI.Lbl($"Total Analyses Run:", 12, 12, color: UI.TextSub));
        summCard.Controls.Add(UI.Lbl(results.Count.ToString(), 12, 32, bold: true, color: UI.Cyan, fontSize: 22f));
        summCard.Controls.Add(UI.Lbl("Avg Viability Score:", 200, 12, color: UI.TextSub));
        summCard.Controls.Add(UI.Lbl(results.Any() ? $"{results.Average(r => r.ViabilityScore):F1}" : "—", 200, 32, bold: true, color: UI.Green, fontSize: 22f));
        summCard.Controls.Add(UI.Lbl("Critical Projects:", 400, 12, color: UI.TextSub));
        summCard.Controls.Add(UI.Lbl(results.Count(r => r.OverallRisk == RiskLevel.Critical).ToString(), 400, 32, bold: true, color: UI.Red, fontSize: 22f));
        summCard.Controls.Add(UI.Lbl("Simulations Run:", 600, 12, color: UI.TextSub));
        summCard.Controls.Add(UI.Lbl(results.Any() ? $"{results.Sum(r => r.MonteCarlo.Simulations):N0}" : "0", 600, 32, bold: true, color: UI.Gold, fontSize: 22f));
        scroll.Controls.Add(summCard); y += 96;

        // History table header
        var thead = new Panel { Location = new Point(20, y), Size = new Size(1160, 30), BackColor = Color.FromArgb(18, 28, 55) };
        thead.Controls.AddRange(new[]
        {
            UI.Lbl("Project",       12,  6, bold: true, color: UI.TextSub),
            UI.Lbl("Analyzed At",   320, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Viability",     500, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Success%",      620, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Risk",          720, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Verdict",       830, 6, bold: true, color: UI.TextSub),
        });
        scroll.Controls.Add(thead); y += 32;

        foreach (var r in results.Take(50))
        {
            var proj = projects.FirstOrDefault(p => p.Id == r.ProjectId);
            var row = new Panel { Location = new Point(20, y), Size = new Size(1160, 38), BackColor = UI.CardBg };
            row.Paint += (s, e) => e.Graphics.DrawLine(new Pen(UI.CardBord), 0, 37, row.Width, 37);
            row.Controls.AddRange(new[]
            {
                UI.Lbl(proj?.Name ?? "Unknown", 12, 10, bold: true, color: UI.TextPri),
                UI.Lbl(r.GeneratedAt.ToString("MMM d, yyyy HH:mm"), 320, 10, color: UI.TextSub),
                UI.Lbl($"{r.ViabilityScore:F1}/100", 500, 10, bold: true, color: UI.ScoreColor(r.ViabilityScore)),
                UI.Lbl($"{r.SuccessProbability:F0}%", 620, 10, color: UI.Green),
                UI.Lbl(r.OverallRisk.ToString(), 720, 10, bold: true, color: UI.RiskLevelColor(r.OverallRisk)),
                UI.Lbl(r.Verdict.Split('—')[0].Trim(), 830, 10, color: UI.ScoreColor(r.ViabilityScore), maxW: 300),
            });
            var viewBtn = UI.Btn("View", 1110, 6, Color.FromArgb(20, 50, 100), w: 44, h: 26);
            if (proj != null)
                viewBtn.Click += (s, e) => _main.Navigate(new ResultDetailPage(proj, r, _data));
            row.Controls.Add(viewBtn);
            scroll.Controls.Add(row); y += 40;
        }

        scroll.Controls.Add(new Panel { Location = new Point(0, y + 20), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }
}
