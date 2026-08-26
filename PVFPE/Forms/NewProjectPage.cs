using PVFPE.Controls;
using PVFPE.Models;
using PVFPE.Services;

namespace PVFPE.Forms;

public class NewProjectPage : UserControl
{
    private readonly DataService _data;
    private readonly MainForm _main;
    private ProjectInput _proj;
    private bool _editMode;

    // Input controls
    private TextBox _name = null!, _notes = null!;
    private ComboBox _industry = null!, _status = null!;
    private NumericUpDown _cost = null!, _budget = null!, _revenue = null!,
        _timeline = null!, _teamSize = null!, _senior = null!, _activeProj = null!,
        _orgCap = null!, _vendorCount = null!, _breakeven = null!,
        _pctComplete = null!, _actualCost = null!, _daysElapsed = null!;
    private TrackBar _vendorRel = null!, _market = null!, _regRisk = null!,
        _competition = null!, _techComplexity = null!, _geoRisk = null!, _supplyRisk = null!;
    private CheckBox _singleVendor = null!;
    private Label _analysisStatus = null!;

    public NewProjectPage(DataService data, MainForm main, ProjectInput? existing = null)
    {
        AutoScaleMode = AutoScaleMode.None;
        _data = data; _main = main;
        _proj = existing ?? new ProjectInput();
        _editMode = existing != null;
        BackColor = UI.PageBg;
        BuildUI();
    }

    private void BuildUI()
    {
        var scroll = UI.ScrollPanel();
        int y = 20;

        scroll.Controls.Add(UI.Lbl(_editMode ? "Edit Project" : "New Project Analysis", 20, y, bold: true, color: UI.Cyan, fontSize: 18f)); y += 36;
        scroll.Controls.Add(UI.Lbl("Configure project parameters for AI-powered viability analysis.", 20, y, color: UI.TextSub)); y += 40;

        // ── SECTION 1: Basics ──────────────────────────────────────────────────
        y = AddSection(scroll, "🏷  Basic Information", y);

        _name = AddTextBox(scroll, "Project Name *", 20, y, 400, _proj.Name); y += 60;

        var row = new Panel { Location = new Point(20, y), Size = new Size(960, 50), BackColor = UI.PageBg };
        _industry = AddCombo(row, "Industry *", 0, 0, typeof(IndustryType), (int)_proj.Industry, 200);
        _status   = AddCombo(row, "Project Status", 230, 0, typeof(ProjectStatus), (int)_proj.Status, 200);
        scroll.Controls.Add(row); y += 70;

        _notes = AddTextBox(scroll, "Notes / Description", 20, y, 600, _proj.Notes, multiline: true, height: 56); y += 80;

        // ── SECTION 2: Financials ──────────────────────────────────────────────
        y = AddSection(scroll, "💰  Financial Parameters", y);

        var finRow = new Panel { Location = new Point(20, y), Size = new Size(960, 50), BackColor = UI.PageBg };
        _cost    = AddNumeric(finRow, "Estimated Cost (₹ Lakhs) *", 0,   0, 0, 999999, (double)_proj.EstimatedCost);
        _budget  = AddNumeric(finRow, "Available Budget (₹ Lakhs)",  230, 0, 0, 999999, (double)_proj.AvailableBudget);
        _revenue = AddNumeric(finRow, "Expected Revenue (₹ Lakhs)",  460, 0, 0, 999999, (double)_proj.ExpectedRevenue);
        _breakeven = AddNumeric(finRow, "Est. Break-Even (months)",  690, 0, 0, 999, (double)_proj.BreakEvenMonths);
        scroll.Controls.Add(finRow); y += 70;

        // ── SECTION 3: Team & Timeline ─────────────────────────────────────────
        y = AddSection(scroll, "👥  Team & Timeline", y);

        var teamRow = new Panel { Location = new Point(20, y), Size = new Size(960, 50), BackColor = UI.PageBg };
        _timeline  = AddNumeric(teamRow, "Timeline (Days) *", 0,   0, 1, 9999, _proj.TimelineDays);
        _teamSize  = AddNumeric(teamRow, "Team Size *",       230, 0, 1, 500,  _proj.TeamSize);
        _senior    = AddNumeric(teamRow, "Senior Experts",    460, 0, 0, 200,  _proj.SeniorExperts);
        scroll.Controls.Add(teamRow); y += 70;

        var orgRow = new Panel { Location = new Point(20, y), Size = new Size(960, 50), BackColor = UI.PageBg };
        _activeProj = AddNumeric(orgRow, "Active Projects in Org", 0,   0, 0, 100, _proj.ActiveProjectsInOrg);
        _orgCap     = AddNumeric(orgRow, "Org Total Capacity",     230, 0, 1, 100, _proj.TotalOrgCapacity == 0 ? 5 : _proj.TotalOrgCapacity);
        scroll.Controls.Add(orgRow); y += 70;

        // ── SECTION 4: Vendor ──────────────────────────────────────────────────
        y = AddSection(scroll, "🏭  Vendor Configuration", y);

        var vendRow = new Panel { Location = new Point(20, y), Size = new Size(960, 60), BackColor = UI.PageBg };
        _vendorCount = AddNumeric(vendRow, "Vendor Count", 0, 0, 0, 50, _proj.VendorCount);
        _vendorRel   = AddSlider(vendRow, "Vendor Reliability (0–10)", 200, 0, _proj.VendorReliabilityScore);
        _singleVendor = new CheckBox
        {
            Text = "⚠  Single Vendor Dependency",
            Location = new Point(620, 20),
            AutoSize = true,
            BackColor = Color.Transparent,
            ForeColor = UI.Gold,
            Checked = _proj.HasSingleVendorDependency,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        vendRow.Controls.Add(_singleVendor);
        scroll.Controls.Add(vendRow); y += 80;

        // ── SECTION 5: Market & Risk ───────────────────────────────────────────
        y = AddSection(scroll, "📈  Market & Risk Factors (0–10)", y);

        var mkRow1 = new Panel { Location = new Point(20, y), Size = new Size(960, 60), BackColor = UI.PageBg };
        _market      = AddSlider(mkRow1, "Market Demand Score",  0,   0, _proj.MarketDemandScore);
        _regRisk     = AddSlider(mkRow1, "Regulatory Risk",      320, 0, _proj.RegulatoryRisk);
        _competition = AddSlider(mkRow1, "Competition Intensity",640, 0, _proj.CompetitionIntensity);
        scroll.Controls.Add(mkRow1); y += 80;

        var mkRow2 = new Panel { Location = new Point(20, y), Size = new Size(960, 60), BackColor = UI.PageBg };
        _techComplexity = AddSlider(mkRow2, "Tech Complexity",     0,   0, _proj.TechComplexity);
        _geoRisk        = AddSlider(mkRow2, "Geopolitical Risk",   320, 0, _proj.GeopoliticalRisk);
        _supplyRisk     = AddSlider(mkRow2, "Supply Chain Risk",   640, 0, _proj.SupplyChainRisk);
        scroll.Controls.Add(mkRow2); y += 80;

        // ── SECTION 6: Live KPIs (Mode 2) ─────────────────────────────────────
        y = AddSection(scroll, "📡  Live KPIs — Mode 2: Ongoing Project (optional)", y);
        scroll.Controls.Add(UI.Lbl("Fill these only if project is already in progress.", 20, y, color: UI.TextSub)); y += 24;

        var liveRow = new Panel { Location = new Point(20, y), Size = new Size(960, 50), BackColor = UI.PageBg };
        _pctComplete = AddNumeric(liveRow, "% Complete",           0,   0, 0, 100, _proj.PercentComplete);
        _actualCost  = AddNumeric(liveRow, "Actual Cost to Date",  230, 0, 0, 999999, (double)_proj.ActualCostToDate);
        _daysElapsed = AddNumeric(liveRow, "Days Elapsed",         460, 0, 0, 9999, _proj.DaysElapsed);
        scroll.Controls.Add(liveRow); y += 80;

        // ── Action buttons ─────────────────────────────────────────────────────
        var analyzeBtn = UI.Btn("🧠  Run AI Analysis", 20, y, UI.Cyan, w: 200);
        analyzeBtn.Click += RunAnalysis;
        scroll.Controls.Add(analyzeBtn);

        var saveOnlyBtn = UI.Btn("💾  Save Only", 232, y, Color.FromArgb(30, 60, 120), w: 120);
        saveOnlyBtn.Click += SaveOnly;
        scroll.Controls.Add(saveOnlyBtn);

        _analysisStatus = UI.Lbl("", 20, y + 50, color: UI.Cyan);
        scroll.Controls.Add(_analysisStatus);

        y += 120;
        scroll.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(1, 1) });
        Controls.Add(scroll);
    }

    private void RunAnalysis(object? s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_name.Text))
        {
            MessageBox.Show("Please enter a project name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CollectInputs();
        _data.SaveProject(_proj);

        _analysisStatus.Text = "⏳  Running 1,000-iteration Monte Carlo simulation...";
        _analysisStatus.ForeColor = UI.Gold;
        Application.DoEvents();

        var result = AIEngine.Analyze(_proj);
        _data.SaveResult(result);

        _analysisStatus.Text = $"✅  Analysis complete! Viability: {result.ViabilityScore:F1}/100  |  {result.Verdict.Split('—')[0].Trim()}";
        _analysisStatus.ForeColor = UI.ScoreColor(result.ViabilityScore);

        Thread.Sleep(400);
        _main.Navigate(new ResultDetailPage(_proj, result, _data));
    }

    private void SaveOnly(object? s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_name.Text)) return;
        CollectInputs();
        _data.SaveProject(_proj);
        MessageBox.Show("Project saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CollectInputs()
    {
        _proj.Name          = _name.Text.Trim();
        _proj.Notes         = _notes.Text.Trim();
        _proj.Industry      = (IndustryType)_industry.SelectedIndex;
        _proj.Status        = (ProjectStatus)_status.SelectedIndex;
        _proj.EstimatedCost = (decimal)_cost.Value;
        _proj.AvailableBudget = (decimal)_budget.Value;
        _proj.ExpectedRevenue = (decimal)_revenue.Value;
        _proj.BreakEvenMonths = (int)_breakeven.Value;
        _proj.TimelineDays  = (int)_timeline.Value;
        _proj.TeamSize      = (int)_teamSize.Value;
        _proj.SeniorExperts = (int)_senior.Value;
        _proj.ActiveProjectsInOrg = (int)_activeProj.Value;
        _proj.TotalOrgCapacity    = (int)_orgCap.Value;
        _proj.VendorCount         = (int)_vendorCount.Value;
        _proj.VendorReliabilityScore = _vendorRel.Value / 10.0;
        _proj.HasSingleVendorDependency = _singleVendor.Checked;
        _proj.MarketDemandScore  = _market.Value / 10.0;
        _proj.RegulatoryRisk     = _regRisk.Value / 10.0;
        _proj.CompetitionIntensity = _competition.Value / 10.0;
        _proj.TechComplexity     = _techComplexity.Value / 10.0;
        _proj.GeopoliticalRisk   = _geoRisk.Value / 10.0;
        _proj.SupplyChainRisk    = _supplyRisk.Value / 10.0;
        _proj.PercentComplete    = (double)_pctComplete.Value;
        _proj.ActualCostToDate   = (decimal)_actualCost.Value;
        _proj.DaysElapsed        = (int)_daysElapsed.Value;
    }

    // ── Form helpers ───────────────────────────────────────────────────────────
    private int AddSection(Panel parent, string title, int y)
    {
        var sep = new Panel { Location = new Point(20, y), Size = new Size(960, 34), BackColor = Color.FromArgb(18, 28, 55) };
        sep.Controls.Add(UI.Lbl(title, 12, 8, bold: true, color: UI.Gold, fontSize: 9.5f));
        sep.Paint += (s, e) => e.Graphics.DrawLine(new Pen(UI.CardBord), 0, 33, sep.Width, 33);
        parent.Controls.Add(sep);
        return y + 44;
    }

    private TextBox AddTextBox(Panel parent, string label, int x, int y, int w, string val,
        bool multiline = false, int height = 28)
    {
        parent.Controls.Add(UI.Lbl(label, x, y, color: UI.TextSub, fontSize: 8.5f));
        var tb = new TextBox
        {
            Text = val,
            Location = new Point(x, y + 20),
            Size = new Size(w, height),
            Font = new Font("Segoe UI", 9.5f),
            BackColor = UI.CardBg,
            ForeColor = UI.TextPri,
            BorderStyle = BorderStyle.FixedSingle,
            Multiline = multiline,
        };
        parent.Controls.Add(tb);
        return tb;
    }

    private ComboBox AddCombo(Panel parent, string label, int x, int y, Type enumType, int selected, int w)
    {
        parent.Controls.Add(UI.Lbl(label, x, y, color: UI.TextSub, fontSize: 8.5f));
        var cb = new ComboBox
        {
            Location = new Point(x, y + 18),
            Size = new Size(w, 26),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9f),
            BackColor = UI.CardBg,
            ForeColor = UI.TextPri,
        };
        foreach (var item in Enum.GetNames(enumType)) cb.Items.Add(item);
        cb.SelectedIndex = Math.Max(0, Math.Min(selected, cb.Items.Count - 1));
        parent.Controls.Add(cb);
        return cb;
    }

    private NumericUpDown AddNumeric(Panel parent, string label, int x, int y, int min, int max, double val)
    {
        parent.Controls.Add(UI.Lbl(label, x, y, color: UI.TextSub, fontSize: 8.5f));
        var n = new NumericUpDown
        {
            Location = new Point(x, y + 18),
            Size = new Size(180, 26),
            Minimum = min, Maximum = max,
            Value = (decimal)Math.Max(min, Math.Min(max, val)),
            Font = new Font("Segoe UI", 9.5f),
            BackColor = UI.CardBg,
            ForeColor = UI.TextPri,
            DecimalPlaces = 0
        };
        parent.Controls.Add(n);
        return n;
    }

    private TrackBar AddSlider(Panel parent, string label, int x, int y, double val)
    {
        parent.Controls.Add(UI.Lbl(label, x, y, color: UI.TextSub, fontSize: 8.5f));

        var valueLabel = new Label
        {
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UI.Cyan,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(x + 200, y),
            Text = val.ToString("F1")
        };

        var tb = new TrackBar
        {
            Location = new Point(x, y + 18),
            Size = new Size(250, 34),
            Minimum = 0, Maximum = 100,
            Value = (int)(val * 10),
            TickFrequency = 10,
            BackColor = UI.PageBg,
        };
        tb.ValueChanged += (s, e) => valueLabel.Text = (tb.Value / 10.0).ToString("F1");
        parent.Controls.AddRange(new Control[] { valueLabel, tb });
        return tb;
    }
}
