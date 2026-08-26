using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class ProjectsPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;

    public ProjectsPage(DataService data, MainForm main)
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

        scroll.Controls.Add(UI.Lbl("All Projects", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 36;

        var newBtn = UI.Btn("+ New Project", 20, y, UI.Green, w: 150);
        newBtn.Click += (s, e) => _main.Navigate(new NewProjectPage(_data, _main));
        scroll.Controls.Add(newBtn); y += 54;

        // Table header
        var headerRow = new Panel { Location = new Point(20, y), Size = new Size(1160, 34), BackColor = Color.FromArgb(18, 28, 55) };
        headerRow.Controls.AddRange(new[]
        {
            UI.Lbl("Project Name", 12, 8, bold: true, color: UI.TextSub),
            UI.Lbl("Industry", 280, 8, bold: true, color: UI.TextSub),
            UI.Lbl("Status", 400, 8, bold: true, color: UI.TextSub),
            UI.Lbl("Viability", 510, 8, bold: true, color: UI.TextSub),
            UI.Lbl("Success%", 610, 8, bold: true, color: UI.TextSub),
            UI.Lbl("Cost (₹L)", 710, 8, bold: true, color: UI.TextSub),
            UI.Lbl("Risk", 820, 8, bold: true, color: UI.TextSub),
            UI.Lbl("Actions", 920, 8, bold: true, color: UI.TextSub),
        });
        scroll.Controls.Add(headerRow); y += 36;

        foreach (var project in _data.GetProjects().OrderByDescending(p => p.CreatedAt))
        {
            var result = _data.GetLatestResult(project.Id);
            var row = CreateProjectRow(project, result, y);
            scroll.Controls.Add(row);
            y += 46;
        }

        if (!_data.GetProjects().Any())
            scroll.Controls.Add(UI.Lbl("No projects yet. Click '+ New Project' to get started.", 20, y, color: UI.TextSub));

        scroll.Controls.Add(new Panel { Location = new Point(0, y + 20), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }

    private Panel CreateProjectRow(ProjectInput p, AnalysisResult? r, int y)
    {
        var row = new Panel { Location = new Point(20, y), Size = new Size(1160, 40), BackColor = UI.CardBg };
        row.Paint += (s, e) => e.Graphics.DrawLine(new Pen(UI.CardBord), 0, 39, row.Width, 39);

        row.Controls.Add(UI.Lbl(p.Name.Length > 28 ? p.Name[..28] + "…" : p.Name, 12, 10, bold: true, color: UI.TextPri));
        row.Controls.Add(UI.Lbl(p.Industry.ToString(), 280, 10, color: UI.TextSub));
        row.Controls.Add(UI.Lbl(p.Status.ToString(), 400, 10,
            color: p.Status == ProjectStatus.InProgress ? UI.Green
                 : p.Status == ProjectStatus.Failed ? UI.Red : UI.TextSub));

        if (r != null)
        {
            row.Controls.Add(UI.Lbl($"{r.ViabilityScore:F0}/100", 510, 10, bold: true, color: UI.ScoreColor(r.ViabilityScore)));
            row.Controls.Add(UI.Lbl($"{r.SuccessProbability:F0}%", 610, 10, color: UI.Green));
            row.Controls.Add(UI.Lbl($"₹{p.EstimatedCost:N0}L", 710, 10, color: UI.Cyan));
            row.Controls.Add(UI.Lbl(r.OverallRisk.ToString(), 820, 10, bold: true, color: UI.RiskLevelColor(r.OverallRisk)));
        }
        else
        {
            row.Controls.Add(UI.Lbl("Not analyzed", 510, 10, color: UI.TextSub));
            row.Controls.Add(UI.Lbl($"₹{p.EstimatedCost:N0}L", 710, 10, color: UI.Cyan));
        }

        // Action buttons
        var viewBtn = UI.Btn("📊 View", 920, 5, Color.FromArgb(20, 60, 120), w: 80, h: 28);
        viewBtn.Click += (s, e) =>
        {
            if (r != null) _main.Navigate(new ResultDetailPage(p, r, _data));
            else _main.Navigate(new NewProjectPage(_data, _main, p));
        };

        var analyzeBtn = UI.Btn("🧠 Analyze", 1010, 5, Color.FromArgb(20, 80, 40), w: 85, h: 28);
        analyzeBtn.Click += (s, e) => _main.Navigate(new NewProjectPage(_data, _main, p));

        var delBtn = UI.Btn("🗑", 1106, 5, Color.FromArgb(80, 15, 20), w: 40, h: 28);
        delBtn.Click += (s, e) =>
        {
            if (MessageBox.Show($"Delete '{p.Name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _data.DeleteProject(p.Id);
                _main.Navigate(new ProjectsPage(_data, _main));
            }
        };

        row.Controls.AddRange(new Control[] { viewBtn, analyzeBtn, delBtn });
        return row;
    }
}
