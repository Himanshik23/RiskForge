using PVFPE.Services;

namespace PVFPE.Forms;

public class SplashForm : Form
{
    private System.Windows.Forms.Timer _timer = null!;
    private ProgressBar _progress = null!;
    private Label _statusLabel = null!;
    private int _step = 0;
    private readonly MainForm _mainForm;

    private static readonly Color Dark   = Color.FromArgb(10, 15, 30);
    private static readonly Color Accent = Color.FromArgb(0, 212, 255);
    private static readonly Color Gold   = Color.FromArgb(255, 180, 0);

    public SplashForm(MainForm mainForm)
    {
        AutoScaleMode = AutoScaleMode.None;
        _mainForm = mainForm;
        BuildUI();
        StartSequence();
    }

    private void BuildUI()
    {
        FormBorderStyle = FormBorderStyle.None;
        Size = new Size(620, 380);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Dark;
        DoubleBuffered = true;
        TopMost = true;

        Paint += (s, e) =>
        {
            using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                ClientRectangle, Dark, Color.FromArgb(20, 30, 60), 135f);
            e.Graphics.FillRectangle(brush, ClientRectangle);

            using var pen = new Pen(Color.FromArgb(30, 0, 212, 255), 1);
            for (int i = 0; i < 5; i++)
                e.Graphics.DrawLine(pen, 0, 80 + i * 50, Width, 80 + i * 50);
        };

        var logo = new Label
        {
            Text = "P-VFPE",
            Font = new Font("Segoe UI", 52f, FontStyle.Bold),
            ForeColor = Accent,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(30, 50)
        };

        var tagline = new Label
        {
            Text = "AI PROJECT VIABILITY & FAILURE PREDICTION ENGINE",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Gold,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(30, 140)
        };

        var sub = new Label
        {
            Text = "Pre-Investment Analysis  •  Live Monitoring  •  Monte Carlo Engine  •  DNA Fingerprinting",
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(160, 190, 220),
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(30, 168)
        };

        _statusLabel = new Label
        {
            Text = "Initializing AI engine...",
            Font = new Font("Segoe UI", 9f, FontStyle.Italic),
            ForeColor = Color.FromArgb(120, 180, 220),
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(30, 310)
        };

        _progress = new ProgressBar
        {
            Location = new Point(30, 335),
            Size = new Size(560, 8),
            Style = ProgressBarStyle.Continuous,
            Maximum = 100,
            Value = 0,
            ForeColor = Accent,
            BackColor = Color.FromArgb(30, 40, 70)
        };

        var version = new Label
        {
            Text = "v1.0   |   Hackathon Edition",
            Font = new Font("Segoe UI", 7.5f),
            ForeColor = Color.FromArgb(80, 110, 150),
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(440, 358)
        };

        Controls.AddRange(new Control[] { logo, tagline, sub, _statusLabel, _progress, version });
    }

    private void StartSequence()
    {
        string[] steps =
        {
            "Loading historical project database...",
            "Calibrating Monte Carlo engine...",
            "Initializing AI scoring models...",
            "Loading industry benchmarks...",
            "Ready! Launching dashboard..."
        };

        _timer = new System.Windows.Forms.Timer { Interval = 600 };
        _timer.Tick += (s, e) =>
        {
            _step++;
            int prog = Math.Min(100, _step * 20);
            _progress.Value = prog;

            if (_step <= steps.Length)
                _statusLabel.Text = steps[_step - 1];

            if (_step >= steps.Length)
            {
                _timer.Stop();
                _mainForm.Show();   // Show the already-constructed MainForm
                _mainForm.BringToFront();
                Close();            // Close splash — Application.Run keeps running via MainForm
            }
        };
        _timer.Start();
    }
}
