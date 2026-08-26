using PVFPE.Services;

namespace PVFPE.Forms;

public class MainForm : Form
{
    private readonly DataService _data;
    private Panel _sidebar = null!, _content = null!;
    private Button? _activeNav;

    // Palette
    public static readonly Color NavBg     = Color.FromArgb(10, 15, 30);
    public static readonly Color NavActive = Color.FromArgb(0, 100, 200);
    public static readonly Color NavHover  = Color.FromArgb(20, 35, 65);
    public static readonly Color PageBg    = Color.FromArgb(15, 22, 45);
    public static readonly Color CardBg    = Color.FromArgb(22, 32, 60);
    public static readonly Color CardBord  = Color.FromArgb(40, 60, 100);
    public static readonly Color TextPrime = Color.FromArgb(220, 235, 255);
    public static readonly Color TextSub   = Color.FromArgb(130, 160, 200);
    public static readonly Color AccentCyan= Color.FromArgb(0, 212, 255);
    public static readonly Color AccentGold= Color.FromArgb(255, 180, 0);
    public static readonly Color GreenOk   = Color.FromArgb(0, 220, 130);
    public static readonly Color RedBad    = Color.FromArgb(255, 60, 80);
    public static readonly Color OrangeWarn= Color.FromArgb(255, 140, 0);

    public MainForm(DataService data)
    {
        // This UI is hand-laid-out with fixed pixel coordinates; disable WinForms'
        // font/DPI auto-scaling so it doesn't distort/overlap those on scaled displays.
        AutoScaleMode = AutoScaleMode.None;
        _data = data;
        InitUI();
        Navigate(new DashboardPage(_data, this));
        // Hidden until SplashForm completes and calls mainForm.Show()
        Visible = false;
    }

    private void InitUI()
    {
        Text = "P-VFPE — AI Project Viability & Failure Prediction Engine";
        Size = new Size(1440, 900);
        MinimumSize = new Size(1200, 720);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = PageBg;
        DoubleBuffered = true;

        // Header
        var header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(8, 12, 25) };
        header.Paint += (s, e) =>
        {
            e.Graphics.DrawLine(new Pen(Color.FromArgb(0, 212, 255, 80)), 0, 49, Width, 49);
        };
        var hTitle = new Label
        {
            Text = "  P-VFPE  |  AI Investment Intelligence Engine",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = AccentCyan,
            AutoSize = true,
            Location = new Point(210, 13),
            BackColor = Color.Transparent
        };
        var hMode = new Label
        {
            Text = "Mode 1: Pre-Investment  |  Mode 2: Live Monitoring",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = TextSub,
            AutoSize = true,
            Location = new Point(650, 16),
            BackColor = Color.Transparent
        };
        var hDate = new Label
        {
            Text = DateTime.Now.ToString("ddd, MMM d, yyyy"),
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = TextSub,
            AutoSize = true,
            Location = new Point(1300, 16),
            BackColor = Color.Transparent
        };
        header.Controls.AddRange(new Control[] { hTitle, hMode, hDate });

        // Sidebar
        _sidebar = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = NavBg };
        _sidebar.Paint += (s, e) =>
        {
            e.Graphics.DrawLine(new Pen(Color.FromArgb(0, 212, 255, 60)), 199, 0, 199, Height);
        };

        var logoPanel = new Panel { Location = new Point(0, 0), Size = new Size(200, 60), BackColor = Color.FromArgb(5, 10, 20) };
        logoPanel.Controls.Add(new Label
        {
            Text = "P-VFPE",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = AccentCyan,
            AutoSize = true,
            Location = new Point(18, 14),
            BackColor = Color.Transparent
        });
        _sidebar.Controls.Add(logoPanel);

        var navItems = new (string icon, string label, Func<Control> page)[]
        {
            ("⬛", "Dashboard",       () => new DashboardPage(_data, this)),
            ("📋", "Projects",        () => new ProjectsPage(_data, this)),
            ("➕", "New Analysis",    () => new NewProjectPage(_data, this)),
            ("📊", "Results",         () => new ResultsPage(_data, this)),
            ("🧪", "Stress Testing",  () => new StressTestPage(_data, this)),
            ("🔬", "Monte Carlo",     () => new MonteCarloPage(_data, this)),
            ("🧬", "Project DNA",     () => new DNAPage(_data, this)),
            ("📡", "Live Monitor",    () => new LiveMonitorPage(_data, this)),
            ("📁", "History",         () => new HistoryPage(_data, this)),
        };

        int ny = 68;
        foreach (var (icon, label, pageFactory) in navItems)
        {
            var btn = CreateNavBtn(icon + "  " + label, ny);
            var pf = pageFactory;
            btn.Click += (s, e) => { SetNav(btn); Navigate(pf()); };
            _sidebar.Controls.Add(btn);
            ny += 46;
        }

        // Content
        _content = new Panel { Dock = DockStyle.Fill, BackColor = PageBg };

        Controls.Add(_content);
        Controls.Add(_sidebar);
        Controls.Add(header);
    }

    private Button CreateNavBtn(string text, int y)
    {
        var b = new Button
        {
            Text = text,
            Location = new Point(0, y),
            Size = new Size(200, 44),
            FlatStyle = FlatStyle.Flat,
            BackColor = NavBg,
            ForeColor = TextSub,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            Font = new Font("Segoe UI", 9f),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.MouseEnter += (s, e) => { if (b != _activeNav) b.BackColor = NavHover; };
        b.MouseLeave += (s, e) => { if (b != _activeNav) b.BackColor = NavBg; };
        return b;
    }

    private void SetNav(Button btn)
    {
        if (_activeNav != null) { _activeNav.BackColor = NavBg; _activeNav.ForeColor = TextSub; }
        _activeNav = btn;
        btn.BackColor = NavActive;
        btn.ForeColor = Color.White;
    }

    public void Navigate(Control page)
    {
        _content.Controls.Clear();
        page.Dock = DockStyle.Fill;
        _content.Controls.Add(page);
    }
}
