using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class MonteCarloPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;

    public MonteCarloPage(DataService data, MainForm main)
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

        scroll.Controls.Add(UI.Lbl("🎲  Monte Carlo Simulation Engine", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 32;
        scroll.Controls.Add(UI.Lbl("1,000-iteration probabilistic simulation across cost, time, and ROI distributions.", 20, y, color: UI.TextSub)); y += 44;

        var projects = _data.GetProjects();
        foreach (var proj in projects)
        {
            var r = _data.GetLatestResult(proj.Id);
            if (r == null) continue;
            var mc = r.MonteCarlo;

            scroll.Controls.Add(UI.Lbl(proj.Name, 20, y, bold: true, color: UI.Gold, fontSize: 12f)); y += 28;

            // Summary stats
            var statRow = new Panel { Location = new Point(20, y), Size = new Size(1160, 90), BackColor = UI.PageBg };
            var stats = new[]
            {
                ("P10 Cost (Best)",   $"₹{mc.P10FinalCost:N0}L",         UI.Green,   0),
                ("P50 Cost (Likely)", $"₹{mc.P50FinalCost:N0}L",         UI.Cyan,    220),
                ("P90 Cost (Worst)",  $"₹{mc.P90FinalCost:N0}L",         UI.Red,     440),
                ("P50 Duration",      $"{mc.P50CompletionDays:N0} days",  UI.Orange,  660),
                ("P50 ROI",           $"{mc.P50ROI:F1}%",                 mc.P50ROI >= 0 ? UI.Green : UI.Red, 880),
            };
            foreach (var (label, val, color, x) in stats)
            {
                var card = UI.Card(x, 0, 210, 88);
                card.Controls.Add(UI.Lbl(val, 12, 20, bold: true, color: color, fontSize: 18f));
                card.Controls.Add(UI.Lbl(label, 12, 64, color: UI.TextSub));
                statRow.Controls.Add(card);
            }
            scroll.Controls.Add(statRow); y += 104;

            // Histograms
            var costHist = new HistogramControl
            {
                Location = new Point(20, y),
                Size = new Size(380, 200),
                Data = mc.CostDistribution,
                BarColor = UI.Orange,
                Title = "Final Cost Distribution (₹ Lakhs)",
                BackColor = UI.CardBg,
                XLabel = "₹ Lakhs"
            };

            var timeHist = new HistogramControl
            {
                Location = new Point(414, y),
                Size = new Size(380, 200),
                Data = mc.TimeDistribution,
                BarColor = UI.Cyan,
                Title = "Completion Time Distribution (Days)",
                BackColor = UI.CardBg,
                XLabel = "Days"
            };

            // Interpretation card
            var interCard = UI.Card(808, y, 374, 200, "📋 Interpretation");
            interCard.Controls.Add(UI.Lbl($"Best case completion:\n{mc.P10CompletionDays:N0} days at ₹{mc.P10FinalCost:N0}L", 12, 40, color: UI.Green));
            interCard.Controls.Add(UI.Lbl($"Most likely:\n{mc.P50CompletionDays:N0} days at ₹{mc.P50FinalCost:N0}L", 12, 96, color: UI.Cyan));
            interCard.Controls.Add(UI.Lbl($"Worst case (P90):\n{mc.P90CompletionDays:N0} days at ₹{mc.P90FinalCost:N0}L", 12, 152, color: UI.Red));

            scroll.Controls.AddRange(new Control[] { costHist, timeHist, interCard });
            y += 216;

            // Separator
            var sep = new Panel { Location = new Point(20, y), Size = new Size(1160, 1), BackColor = UI.CardBord };
            scroll.Controls.Add(sep); y += 20;
        }

        if (!projects.Any())
            scroll.Controls.Add(UI.Lbl("No analyzed projects. Add a project and run analysis first.", 20, y, color: UI.TextSub));

        scroll.Controls.Add(new Panel { Location = new Point(0, y + 20), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }
}
