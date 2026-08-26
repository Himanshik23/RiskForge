using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class LiveMonitorPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;
    private System.Windows.Forms.Timer _refreshTimer = null!;
    private Panel _alertsPanel = null!;

    public LiveMonitorPage(DataService data, MainForm main)
    {
        AutoScaleMode = AutoScaleMode.None;
        _data = data; _main = main;
        BackColor = UI.PageBg;
        BuildUI();
        StartLivePulse();
    }

    private void BuildUI()
    {
        var scroll = UI.ScrollPanel();
        int y = 20;

        scroll.Controls.Add(UI.Lbl("📡  Live Project Risk Monitor", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 32;

        var liveDot = new Label
        {
            Text = "● LIVE",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UI.Green,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(400, y - 30)
        };
        scroll.Controls.Add(liveDot);

        scroll.Controls.Add(UI.Lbl("Real-time KPI tracking and dynamic risk scoring for in-progress projects.", 20, y, color: UI.TextSub)); y += 44;

        var liveProjects = _data.GetProjects().Where(p => p.Status == ProjectStatus.InProgress).ToList();

        if (!liveProjects.Any())
        {
            var noLiveCard = UI.Card(20, y, 600, 80);
            noLiveCard.Controls.Add(UI.Lbl("No in-progress projects found.", 16, 16, color: UI.TextSub));
            noLiveCard.Controls.Add(UI.Lbl("Set a project status to 'InProgress' to see it here.", 16, 40, color: UI.TextSub, fontSize: 8.5f));
            scroll.Controls.Add(noLiveCard); y += 96;
        }

        foreach (var proj in liveProjects)
        {
            var r = _data.GetLatestResult(proj.Id);
            var card = CreateLiveCard(proj, r);
            card.Location = new Point(20, y);
            scroll.Controls.Add(card);
            y += card.Height + 16;
        }

        // Early warning alerts panel
        scroll.Controls.Add(UI.Lbl("⚠  Early Warning Alerts", 20, y, bold: true, color: UI.Red, fontSize: 12f)); y += 30;
        _alertsPanel = new Panel { Location = new Point(20, y), Size = new Size(1160, 200), BackColor = UI.PageBg };
        RefreshAlerts(liveProjects);
        scroll.Controls.Add(_alertsPanel);

        scroll.Controls.Add(new Panel { Location = new Point(0, y + 220), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }

    private Panel CreateLiveCard(ProjectInput p, AnalysisResult? r)
    {
        var card = UI.Card(0, 0, 1160, 200, $"📡  {p.Name}  —  Live Status");

        // Progress bar
        int progW = (int)(p.PercentComplete / 100.0 * 700);
        var progBg = new Panel { Location = new Point(12, 40), Size = new Size(700, 18), BackColor = Color.FromArgb(30, 50, 90) };
        var progFg = new Panel { Location = new Point(0, 0), Size = new Size(Math.Max(4, progW), 18), BackColor = UI.Cyan };
        progBg.Controls.Add(progFg);
        card.Controls.Add(progBg);
        card.Controls.Add(UI.Lbl($"{p.PercentComplete:F0}% complete", 718, 40, color: UI.Cyan, fontSize: 9.5f));

        // Budget burn rate
        double burnRate = (p.PercentComplete > 0 && p.EstimatedCost > 0)
            ? ((double)p.ActualCostToDate / (double)p.EstimatedCost) / (p.PercentComplete / 100.0)
            : 1.0;
        var burnColor = burnRate <= 1.05 ? UI.Green : burnRate <= 1.20 ? UI.Gold : UI.Red;

        // KPI grid
        var kpis = new[]
        {
            ("Days Elapsed",      p.DaysElapsed.ToString(),                  UI.TextPri, 12,  80),
            ("Days Remaining",    $"{Math.Max(0, p.TimelineDays - p.DaysElapsed)}d", p.DaysElapsed > p.TimelineDays ? UI.Red : UI.Green, 170, 80),
            ("Actual Cost",       $"₹{p.ActualCostToDate:N0}L",              UI.Orange,  340, 80),
            ("Budget Used",       $"{(p.EstimatedCost > 0 ? p.ActualCostToDate / p.EstimatedCost * 100 : 0):F0}%", burnColor, 520, 80),
            ("Burn Rate",         $"{burnRate:F2}x",                         burnColor,  680, 80),
        };
        foreach (var (label, val, color, x, cy) in kpis)
        {
            card.Controls.Add(UI.Lbl(label, x, cy, color: UI.TextSub, fontSize: 8.5f));
            card.Controls.Add(UI.Lbl(val, x, cy + 18, bold: true, color: color, fontSize: 12f));
        }

        if (r != null)
        {
            card.Controls.Add(UI.Lbl($"Dynamic Risk Score: {r.ViabilityScore:F0}/100", 12, 130, bold: true, color: UI.ScoreColor(r.ViabilityScore), fontSize: 11f));
            card.Controls.Add(UI.Lbl($"Success Probability: {r.SuccessProbability:F0}%", 260, 130, color: UI.Green));
            card.Controls.Add(UI.Lbl($"Risk Level: {r.OverallRisk}", 480, 130, bold: true, color: UI.RiskLevelColor(r.OverallRisk)));

            var gauge = new GaugeControl { Location = new Point(900, 36), Size = new Size(150, 110), Value = r.ViabilityScore, CenterLabel = "Risk Score", BackColor = UI.CardBg };
            card.Controls.Add(gauge);
        }

        // Re-analyze button
        var reAnalyzeBtn = UI.Btn("🔄  Re-Analyze", 12, 160, Color.FromArgb(20, 50, 100), w: 130);
        reAnalyzeBtn.Click += (s, e) =>
        {
            var newResult = AIEngine.Analyze(p);
            _data.SaveResult(newResult);
            MessageBox.Show($"Re-analysis complete!\nViability: {newResult.ViabilityScore:F1}/100", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        card.Controls.Add(reAnalyzeBtn);

        return card;
    }

    private void RefreshAlerts(List<ProjectInput> liveProjects)
    {
        _alertsPanel.Controls.Clear();
        int ay = 0;
        foreach (var proj in liveProjects)
        {
            // Burn rate alert
            if (proj.PercentComplete > 0 && proj.EstimatedCost > 0)
            {
                double burn = ((double)proj.ActualCostToDate / (double)proj.EstimatedCost) / (proj.PercentComplete / 100.0);
                if (burn > 1.15)
                {
                    var alertCard = CreateAlertCard($"🔴  [{proj.Name}] Budget Burn Rate: {burn:F2}x — OVER BUDGET",
                        "Immediate action required. Project spending exceeds plan. Review and reforecast.", UI.Red, ay);
                    _alertsPanel.Controls.Add(alertCard); ay += 52;
                }
            }

            // Schedule alert
            if (proj.DaysElapsed > proj.TimelineDays * 0.8 && proj.PercentComplete < 70)
            {
                var alertCard = CreateAlertCard($"⚠  [{proj.Name}] Schedule Delay Risk",
                    $"{proj.DaysElapsed} of {proj.TimelineDays} days used but only {proj.PercentComplete:F0}% complete.", UI.Orange, ay);
                _alertsPanel.Controls.Add(alertCard); ay += 52;
            }
        }

        if (ay == 0)
            _alertsPanel.Controls.Add(UI.Lbl("✅  No critical alerts at this time. All monitored projects within acceptable parameters.", 0, 12, color: UI.Green));
    }

    private Panel CreateAlertCard(string title, string msg, Color color, int y)
    {
        var card = new Panel { Location = new Point(0, y), Size = new Size(1160, 46), BackColor = Color.FromArgb(30, 15, 15) };
        card.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(color, 1.5f), 0, 0, card.Width - 1, card.Height - 1);
        card.Controls.Add(UI.Lbl(title, 10, 6, bold: true, color: color));
        card.Controls.Add(UI.Lbl(msg, 10, 26, color: UI.TextSub, fontSize: 8.5f));
        return card;
    }

    private void StartLivePulse()
    {
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 5000 };
        _refreshTimer.Tick += (s, e) =>
        {
            // Flash the LIVE dot (visual pulse)
        };
        _refreshTimer.Start();
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _refreshTimer?.Stop();
        base.OnHandleDestroyed(e);
    }
}
