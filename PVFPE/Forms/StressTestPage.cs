using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class StressTestPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;
    private ComboBox _projectSelector = null!;
    private TrackBar _laborTb = null!, _costTb = null!, _delayTb = null!, _marketTb = null!;
    private Label _laborVal = null!, _costVal = null!, _delayVal = null!, _marketVal = null!;
    private Panel _resultsPanel = null!;

    public StressTestPage(DataService data, MainForm main)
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

        scroll.Controls.Add(UI.Lbl("🧪  Assumption Stress Testing Engine", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 32;
        scroll.Controls.Add(UI.Lbl("Simulate adverse conditions and see how they impact project viability in real time.", 20, y, color: UI.TextSub)); y += 44;

        // Project selector
        scroll.Controls.Add(UI.Lbl("Select Project:", 20, y, color: UI.TextSub)); y += 22;
        _projectSelector = new ComboBox
        {
            Location = new Point(20, y),
            Size = new Size(400, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = UI.CardBg,
            ForeColor = UI.TextPri,
            Font = new Font("Segoe UI", 10f)
        };
        _projectSelector.Items.Add("— Select a project —");
        foreach (var p in _data.GetProjects()) _projectSelector.Items.Add(p.Name);
        _projectSelector.SelectedIndex = 0;
        scroll.Controls.Add(_projectSelector); y += 44;

        // Stress controls
        scroll.Controls.Add(UI.Lbl("Configure Stress Scenario", 20, y, bold: true, color: UI.Gold, fontSize: 12f)); y += 32;

        var sliderCard = UI.Card(20, y, 700, 200);
        int sy = 16;

        (string label, string unit, string desc)[] sliders =
        {
            ("Labor Productivity Drop", "%", "How much team productivity decreases (e.g. due to attrition)"),
            ("Material/Cost Spike", "%", "How much vendor or material costs increase above estimate"),
            ("Vendor Delay", " days", "How many days the critical vendor delivery slips"),
            ("Market Demand Drop", "%", "Post-launch demand reduction from projections"),
        };

        var trackBars = new TrackBar[4];
        var valLabels = new Label[4];
        for (int i = 0; i < sliders.Length; i++)
        {
            var idx = i;
            sliderCard.Controls.Add(UI.Lbl($"{sliders[i].label} ({sliders[i].unit.Trim()}):", 12, sy, color: UI.TextSub));
            sliderCard.Controls.Add(UI.Lbl(sliders[i].desc, 300, sy, color: UI.TextSub, fontSize: 7.5f));

            valLabels[i] = new Label { Text = "0" + sliders[i].unit, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = UI.Cyan, AutoSize = true, BackColor = Color.Transparent, Location = new Point(240, sy) };
            sliderCard.Controls.Add(valLabels[i]);

            trackBars[i] = new TrackBar
            {
                Location = new Point(12, sy + 18),
                Size = new Size(650, 28),
                Minimum = 0, Maximum = 50,
                Value = 0, TickFrequency = 5,
                BackColor = UI.CardBg
            };
            var tb = trackBars[i]; var vl = valLabels[i]; var unit = sliders[i].unit;
            tb.ValueChanged += (s, e) => vl.Text = tb.Value + unit;
            sliderCard.Controls.Add(tb);
            sy += 48;
        }
        _laborTb  = trackBars[0]; _laborVal  = valLabels[0];
        _costTb   = trackBars[1]; _costVal   = valLabels[1];
        _delayTb  = trackBars[2]; _delayVal  = valLabels[2];
        _marketTb = trackBars[3]; _marketVal = valLabels[3];
        scroll.Controls.Add(sliderCard); y += 216;

        var runBtn = UI.Btn("▶  Run Stress Test", 20, y, UI.Red, w: 200);
        runBtn.Click += RunStressTest;
        var resetBtn = UI.Btn("↺  Reset", 232, y, Color.FromArgb(40, 60, 100), w: 100);
        resetBtn.Click += (s, e) => { foreach (var tb in trackBars) tb.Value = 0; };
        scroll.Controls.AddRange(new Control[] { runBtn, resetBtn }); y += 56;

        // Results area
        _resultsPanel = new Panel { Location = new Point(20, y), Size = new Size(1160, 400), BackColor = UI.PageBg };
        scroll.Controls.Add(_resultsPanel);

        scroll.Controls.Add(new Panel { Location = new Point(0, y + 420), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }

    private void RunStressTest(object? s, EventArgs e)
    {
        if (_projectSelector.SelectedIndex <= 0)
        {
            MessageBox.Show("Please select a project first.", "No Project Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var projects = _data.GetProjects();
        var proj = projects[_projectSelector.SelectedIndex - 1];
        var baseResult = _data.GetLatestResult(proj.Id) ?? AIEngine.Analyze(proj);

        double labor  = _laborTb.Value;
        double cost   = _costTb.Value;
        double delay  = _delayTb.Value;
        double market = _marketTb.Value;

        // Compute new stressed viability
        double totalImpact = labor * 0.35 + cost * 0.25 + delay * 0.15 + market * 0.20;
        if (proj.HasSingleVendorDependency) totalImpact *= 1.25;
        if (proj.TechComplexity > 7) totalImpact *= 1.15;

        double stressedViability = Math.Max(0, Math.Min(100, baseResult.ViabilityScore - totalImpact));
        double stressedSuccess   = Math.Max(0, Math.Min(100, baseResult.SuccessProbability - totalImpact * 0.8));

        _resultsPanel.Controls.Clear();
        int ry = 0;

        // Scenario title
        _resultsPanel.Controls.Add(UI.Lbl($"Stress Test Results for: {proj.Name}", 0, ry, bold: true, color: UI.Gold, fontSize: 12f)); ry += 30;

        // Before/After comparison
        var beforeCard = UI.Card(0, ry, 280, 100, "📊 Baseline");
        beforeCard.Controls.Add(UI.Lbl($"Viability:  {baseResult.ViabilityScore:F1}/100", 12, 38, bold: true, color: UI.ScoreColor(baseResult.ViabilityScore)));
        beforeCard.Controls.Add(UI.Lbl($"Success:   {baseResult.SuccessProbability:F1}%", 12, 62, color: UI.Green));
        beforeCard.Controls.Add(UI.Lbl($"Risk:       {baseResult.OverallRisk}", 12, 82, color: UI.RiskLevelColor(baseResult.OverallRisk)));

        var afterCard = UI.Card(296, ry, 280, 100, "⚡ After Stress");
        afterCard.Controls.Add(UI.Lbl($"Viability:  {stressedViability:F1}/100", 12, 38, bold: true, color: UI.ScoreColor(stressedViability)));
        afterCard.Controls.Add(UI.Lbl($"Success:   {stressedSuccess:F1}%", 12, 62, color: UI.ScoreColor(stressedSuccess)));

        var newRisk = stressedViability >= 70 ? RiskLevel.Low : stressedViability >= 55 ? RiskLevel.Medium : stressedViability >= 40 ? RiskLevel.High : RiskLevel.Critical;
        afterCard.Controls.Add(UI.Lbl($"Risk:       {newRisk}", 12, 82, color: UI.RiskLevelColor(newRisk)));

        var deltaCard = UI.Card(592, ry, 280, 100, "📉 Delta (Impact)");
        double vDelta = stressedViability - baseResult.ViabilityScore;
        deltaCard.Controls.Add(UI.Lbl($"Viability: {vDelta:+0.0;-0.0} pts", 12, 38, bold: true, color: vDelta < -20 ? UI.Red : UI.Orange));
        deltaCard.Controls.Add(UI.Lbl($"Total Impact: {totalImpact:F1} pts", 12, 62, color: UI.Orange));
        deltaCard.Controls.Add(UI.Lbl(totalImpact > 30 ? "⚠  CRITICAL IMPACT" : totalImpact > 15 ? "⚠  HIGH IMPACT" : "ℹ  MODERATE", 12, 82, bold: true, color: totalImpact > 30 ? UI.Red : UI.Gold));

        _resultsPanel.Controls.AddRange(new Control[] { beforeCard, afterCard, deltaCard });
        ry += 116;

        // Bar chart comparison
        var barChart = new BarChartControl
        {
            Location = new Point(0, ry),
            Size = new Size(600, 180),
            BackColor = UI.CardBg,
            Title = "Viability & Success — Before vs After",
            MaxValue = 100,
            Bars = new List<(string, double, Color)>
            {
                ("Viability\nBaseline", baseResult.ViabilityScore, UI.Cyan),
                ("Viability\nStressed", stressedViability, UI.ScoreColor(stressedViability)),
                ("Success%\nBaseline", baseResult.SuccessProbability, Color.FromArgb(0, 180, 100)),
                ("Success%\nStressed", stressedSuccess, UI.ScoreColor(stressedSuccess)),
            }
        };
        _resultsPanel.Controls.Add(barChart); ry += 190;

        // Survival advice
        var adviceCard = UI.Card(0, ry, 880, 60, "🧠  Stress Mitigation Advice");
        string advice = totalImpact > 30
            ? "CRITICAL: This scenario makes the project non-viable. Abandon or fundamentally redesign before investing."
            : totalImpact > 15
            ? "HIGH: Add 20% cost buffer and 30% schedule buffer. Immediately source backup vendors."
            : "MODERATE: Manageable with proper risk reserves. Review and activate contingency plans.";
        adviceCard.Controls.Add(UI.Lbl(advice, 12, 36, color: totalImpact > 30 ? UI.Red : totalImpact > 15 ? UI.Orange : UI.Green, maxW: 850));
        _resultsPanel.Controls.Add(adviceCard);
    }
}
