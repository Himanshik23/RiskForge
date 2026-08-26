# P-VFPE — AI Project Viability & Failure Prediction Engine
### Hackathon Edition | C# .NET 8 Windows Forms

---

## 🏆 What This Is

**P-VFPE** is a full-stack AI Investment Intelligence Desktop Application.
It answers the question:

> *"Should this project exist at all?"*

Unlike project management tools, P-VFPE focuses on **investment decision intelligence** —
predicting failure risk before you spend a single rupee.

---

## ✨ All Features Implemented

| Feature | Page | Status |
|---|---|---|
| Mode 1: Pre-Investment Feasibility Predictor | New Analysis | ✅ |
| Mode 2: Live Project Risk Engine | Live Monitor | ✅ |
| Viability Score (0–100) | Result Report | ✅ |
| Success Probability % | Result Report | ✅ |
| Estimated Cost Overrun % | Result Report | ✅ |
| Estimated Delay % | Result Report | ✅ |
| Risk Heatmap | Result Report | ✅ Custom-drawn control |
| Break-Even Prediction | Result Report | ✅ |
| NPV (Pessimistic / Base / Optimistic) | Result Report | ✅ |
| Assumption Stress Testing Engine | Stress Testing | ✅ Interactive sliders |
| Historical Pattern Matching | Result Report | ✅ 10-industry DB |
| Dependency Risk Graph | Result Report | ✅ |
| Market Sensitivity Predictor | AI Engine | ✅ |
| Organizational Capacity Risk | AI Engine | ✅ |
| Dynamic Break-Even Predictor | AI Engine | ✅ |
| Project DNA Fingerprint | DNA Page | ✅ Radar chart |
| DNA Comparison Table | DNA Page | ✅ |
| Monte Carlo Simulation (1000 runs) | Monte Carlo | ✅ Histograms |
| Percentile Analysis (P10/P50/P90) | Monte Carlo | ✅ |
| AI Recommendations | Result Report | ✅ |
| Board-level Verdict | Result Report | ✅ |
| Live KPI monitoring (Mode 2) | Live Monitor | ✅ |
| Burn Rate tracking | Live Monitor | ✅ |
| Early Warning Alerts | Live Monitor | ✅ |
| Analysis History | History | ✅ Audit trail |

---

## 🚀 Getting Started

### Requirements
- **Windows 10/11**
- **.NET 8 SDK** from https://dotnet.microsoft.com/download/dotnet/8.0
- **Visual Studio 2022** with ".NET Desktop Development" workload

### Run
```bash
# Option A — Visual Studio
Open PVFPE.sln → Press F5

# Option B — CLI
cd PVFPE
dotnet run
```

Sample projects load automatically on first launch.

---

## 🗂 Project Structure

```
PVFPE/
├── PVFPE.sln
└── PVFPE/
    ├── Program.cs
    ├── PVFPE.csproj
    ├── Models/
    │   └── Models.cs              ← All data models
    ├── Services/
    │   ├── AIEngine.cs            ← Core AI + Monte Carlo
    │   └── DataService.cs         ← JSON persistence
    ├── Controls/
    │   └── UIControls.cs          ← GaugeControl, RadarControl, HistogramControl,
    │                                 RiskHeatmapControl, BarChartControl, UI helpers
    └── Forms/
        ├── SplashForm.cs          ← Animated loading screen
        ├── MainForm.cs            ← Shell with sidebar navigation
        ├── DashboardPage.cs       ← Executive overview
        ├── NewProjectPage.cs      ← Input form (Mode 1 + 2)
        ├── ResultDetailPage.cs    ← Full analysis report
        ├── ProjectsPage.cs        ← Project list
        ├── StressTestPage.cs      ← Interactive what-if simulator
        ├── MonteCarloPage.cs      ← MC histograms & percentiles
        ├── DNAPage.cs             ← Radar chart + comparison table
        ├── LiveMonitorPage.cs     ← Mode 2 live monitoring
        └── OtherPages.cs          ← ResultsPage, HistoryPage
```

---

## 🧮 AI Engine Logic

### Viability Score (weighted multi-factor)
```
Viability = Financial(25%) + Team(20%) + Market(20%) + Vendor(15%) + Risk(10%) + OrgCapacity(10%)
           − DNA Penalties
           − Live Mode burn rate penalties
```

### Monte Carlo
- 1,000 iterations with **Triangular distributions** for cost/time
- **Box-Muller Normal distribution** for market variability
- Outputs P10 / P50 / P90 percentiles for cost, time, ROI

### Historical Pattern Matching
- 10-industry database with:
  - Average delay rates
  - Average cost overrun rates
  - Average success rates
- Adjusts by budget range and team configuration

### Stress Testing
- Custom impact formula:
  `Impact = Labor×0.35 + Cost×0.25 + Delay×0.15 + Market×0.20`
- Amplified if: single-vendor dependency or tech complexity > 7

### Project DNA
6 dimensions, each 0–100:
- Complexity Index
- Financial Aggressiveness
- Resource Intensity
- Vendor Dependency Ratio
- Risk Fragility Index
- Organizational Stress

---

## 🎨 Design System

- **Dark theme** inspired by Bloomberg Terminal & enterprise dashboards
- **Color coding:** Cyan (info), Gold (warning), Red (critical), Green (good)
- **Custom GDI+ controls:** no third-party charting library required
- **Animated splash screen** with sequential loading

---

*Built for Hackathon — Domain: Generic Industrial / Enterprise | Feb 2026*
*"We are not building a project management tool. We are building an AI Investment Intelligence Engine that predicts whether a project should exist at all."*
