namespace PVFPE.Models;

public enum IndustryType
{
    Manufacturing, Infrastructure, Software, Healthcare,
    Retail, Energy, Finance, Construction, Agriculture, Other
}

public enum ProjectStatus { PreInvestment, Planning, InProgress, OnHold, Completed, Failed }

public enum RiskLevel { Low, Medium, High, Critical }

// ── Core Project ────────────────────────────────────────────────────────────
public class ProjectInput
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public IndustryType Industry { get; set; }
    public ProjectStatus Status { get; set; }

    // Financials
    public decimal EstimatedCost { get; set; }       // ₹ lakhs
    public decimal AvailableBudget { get; set; }
    public decimal ExpectedRevenue { get; set; }
    public int BreakEvenMonths { get; set; }          // estimated

    // Time
    public int TimelineDays { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;

    // Team
    public int TeamSize { get; set; }
    public int SeniorExperts { get; set; }
    public int ActiveProjectsInOrg { get; set; }
    public int TotalOrgCapacity { get; set; }         // max parallel projects

    // Vendor
    public int VendorCount { get; set; }
    public double VendorReliabilityScore { get; set; }  // 0–10
    public bool HasSingleVendorDependency { get; set; }

    // Market
    public double MarketDemandScore { get; set; }      // 0–10
    public double RegulatoryRisk { get; set; }         // 0–10
    public double CompetitionIntensity { get; set; }   // 0–10

    // Risk factors (0–10 each)
    public double TechComplexity { get; set; }
    public double GeopoliticalRisk { get; set; }
    public double SupplyChainRisk { get; set; }

    // Live KPIs (Mode 2)
    public double PercentComplete { get; set; }
    public decimal ActualCostToDate { get; set; }
    public int DaysElapsed { get; set; }
    public double TeamProductivity { get; set; } = 1.0;  // 1.0 = 100%

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string Notes { get; set; } = "";
}

// ── AI Output ────────────────────────────────────────────────────────────────
public class AnalysisResult
{
    public Guid ProjectId { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.Now;

    // Core scores
    public double ViabilityScore { get; set; }        // 0–100
    public double SuccessProbability { get; set; }    // 0–100
    public double FailureProbability => 100 - SuccessProbability;
    public double EstimatedCostOverrunPercent { get; set; }
    public double EstimatedDelayPercent { get; set; }

    // Financial
    public double BreakEvenMonth { get; set; }
    public double NPVLow { get; set; }
    public double NPVMid { get; set; }
    public double NPVHigh { get; set; }

    // DNA
    public ProjectDNA DNA { get; set; } = new();

    // Monte Carlo
    public MonteCarloResult MonteCarlo { get; set; } = new();

    // Heatmap risks
    public List<RiskItem> RiskItems { get; set; } = new();

    // Historical pattern
    public HistoricalPattern Pattern { get; set; } = new();

    // Dependency graph
    public List<DependencyNode> DependencyGraph { get; set; } = new();

    // Stress test
    public List<StressScenario> StressScenarios { get; set; } = new();

    // Recommendations
    public List<string> Recommendations { get; set; } = new();
    public RiskLevel OverallRisk { get; set; }
    public string Verdict { get; set; } = "";
}

public class ProjectDNA
{
    public double ComplexityIndex { get; set; }            // 0–100
    public double FinancialAggressiveness { get; set; }    // 0–100
    public double ResourceIntensity { get; set; }          // 0–100
    public double VendorDependencyRatio { get; set; }      // 0–100
    public double RiskFragilityIndex { get; set; }         // 0–100
    public double OrganizationalStress { get; set; }       // 0–100
}

public class MonteCarloResult
{
    public double P10CompletionDays { get; set; }
    public double P50CompletionDays { get; set; }
    public double P90CompletionDays { get; set; }
    public double P10FinalCost { get; set; }
    public double P50FinalCost { get; set; }
    public double P90FinalCost { get; set; }
    public double P10ROI { get; set; }
    public double P50ROI { get; set; }
    public double P90ROI { get; set; }
    public List<double> CostDistribution { get; set; } = new();
    public List<double> TimeDistribution { get; set; } = new();
    public int Simulations { get; set; } = 1000;
}

public class RiskItem
{
    public string Category { get; set; } = "";
    public string Name { get; set; } = "";
    public double Probability { get; set; }    // 0–1
    public double Impact { get; set; }         // 0–1
    public RiskLevel Level { get; set; }
    public string Mitigation { get; set; } = "";
}

public class HistoricalPattern
{
    public int SimilarProjectsFound { get; set; }
    public double AvgDelayRate { get; set; }
    public double AvgCostOverrunRate { get; set; }
    public double AvgSuccessRate { get; set; }
    public string MatchDescription { get; set; } = "";
}

public class DependencyNode
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";   // Task / Vendor / Resource
    public int Dependents { get; set; }
    public bool IsCritical { get; set; }
    public double FragilityScore { get; set; }
}

public class StressScenario
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public double NewViabilityScore { get; set; }
    public double NewSuccessProbability { get; set; }
    public double ImpactDelta { get; set; }   // change from base
    public RiskLevel ResultRisk { get; set; }
}
