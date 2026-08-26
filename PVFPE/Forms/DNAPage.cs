using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class DNAPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;

    public DNAPage(DataService data, MainForm main)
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

        scroll.Controls.Add(UI.Lbl("🧬  Project DNA Fingerprint Comparison", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 32;
        scroll.Controls.Add(UI.Lbl("Compare structural fragility, financial aggression, and risk profile across all projects.", 20, y, color: UI.TextSub)); y += 44;

        var projects = _data.GetProjects().ToList();
        var results  = projects.Select(p => _data.GetLatestResult(p.Id)).Where(r => r != null).ToList();

        if (!results.Any())
        {
            scroll.Controls.Add(UI.Lbl("No analyzed projects found.", 20, y, color: UI.TextSub));
            Controls.Add(scroll);
            return;
        }

        // Radar grids - 3 per row
        int rx = 20, radarY = y;
        int radarCount = 0;
        foreach (var proj in projects)
        {
            var r = _data.GetLatestResult(proj.Id);
            if (r == null) continue;

            var dnaCard = UI.Card(rx, radarY, 370, 340, $"🧬 {proj.Name}");
            var radar = new RadarControl
            {
                Location = new Point(10, 38),
                Size = new Size(348, 280),
                BackColor = UI.CardBg,
                FillColor = Color.FromArgb(70, 0, 212, 255),
                LineColor = UI.Cyan,
                Axes = new List<(string, double)>
                {
                    ("Complexity",  r.DNA.ComplexityIndex),
                    ("Financial",   r.DNA.FinancialAggressiveness),
                    ("Resource\nIntensity", r.DNA.ResourceIntensity),
                    ("Vendor\nDep.", r.DNA.VendorDependencyRatio),
                    ("Fragility",   r.DNA.RiskFragilityIndex),
                    ("Org\nStress", r.DNA.OrganizationalStress),
                }
            };
            dnaCard.Controls.Add(radar);

            // Scores strip
            var stripY = 318;
            dnaCard.Controls.Add(UI.Lbl($"Viability: {r.ViabilityScore:F0}", 12, stripY, bold: true, color: UI.ScoreColor(r.ViabilityScore)));
            dnaCard.Controls.Add(UI.Lbl($"Risk: {r.OverallRisk}", 200, stripY, color: UI.RiskLevelColor(r.OverallRisk)));

            scroll.Controls.Add(dnaCard);
            rx += 384;
            radarCount++;
            if (radarCount % 3 == 0) { rx = 20; radarY += 360; }
        }

        y = radarY + (radarCount % 3 != 0 ? 360 : 0) + 20;

        // DNA Comparison table
        scroll.Controls.Add(UI.Lbl("DNA Scores Comparison Table", 20, y, bold: true, color: UI.Gold, fontSize: 12f)); y += 32;

        // Header
        var tableHead = new Panel { Location = new Point(20, y), Size = new Size(1160, 30), BackColor = Color.FromArgb(18, 28, 55) };
        tableHead.Controls.AddRange(new[]
        {
            UI.Lbl("Project", 12, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Complexity", 210, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Financial Agg.", 340, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Resource Int.", 470, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Vendor Dep.", 600, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Fragility", 730, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Org Stress", 860, 6, bold: true, color: UI.TextSub),
            UI.Lbl("Viability", 990, 6, bold: true, color: UI.TextSub),
        });
        scroll.Controls.Add(tableHead); y += 32;

        foreach (var proj in projects)
        {
            var r = _data.GetLatestResult(proj.Id);
            if (r == null) continue;
            var row = new Panel { Location = new Point(20, y), Size = new Size(1160, 38), BackColor = UI.CardBg };
            row.Paint += (s, e) => e.Graphics.DrawLine(new Pen(UI.CardBord), 0, 37, row.Width, 37);

            Color DnaColor(double v) => v >= 70 ? UI.Red : v >= 45 ? UI.Orange : UI.Green;

            row.Controls.AddRange(new[]
            {
                UI.Lbl(proj.Name.Length > 22 ? proj.Name[..22] + "…" : proj.Name, 12, 10, bold: true, color: UI.TextPri),
                UI.Lbl($"{r.DNA.ComplexityIndex:F0}", 210, 10, color: DnaColor(r.DNA.ComplexityIndex)),
                UI.Lbl($"{r.DNA.FinancialAggressiveness:F0}", 340, 10, color: DnaColor(r.DNA.FinancialAggressiveness)),
                UI.Lbl($"{r.DNA.ResourceIntensity:F0}", 470, 10, color: DnaColor(r.DNA.ResourceIntensity)),
                UI.Lbl($"{r.DNA.VendorDependencyRatio:F0}", 600, 10, color: DnaColor(r.DNA.VendorDependencyRatio)),
                UI.Lbl($"{r.DNA.RiskFragilityIndex:F0}", 730, 10, color: DnaColor(r.DNA.RiskFragilityIndex)),
                UI.Lbl($"{r.DNA.OrganizationalStress:F0}", 860, 10, color: DnaColor(r.DNA.OrganizationalStress)),
                UI.Lbl($"{r.ViabilityScore:F0}/100", 990, 10, bold: true, color: UI.ScoreColor(r.ViabilityScore)),
            });

            scroll.Controls.Add(row); y += 40;
        }

        y += 24;
        scroll.Controls.Add(UI.Lbl("Lower DNA scores (green) = healthier. Higher = more risky/aggressive. Fragility > 70 = immediate attention required.", 20, y, color: UI.TextSub, fontSize: 8.5f));

        scroll.Controls.Add(new Panel { Location = new Point(0, y + 30), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }
}
