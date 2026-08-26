using PVFPE.Models;

namespace PVFPE.Services;

/// <summary>
/// P-VFPE AI Engine — runs all analytical models:
/// 1. Viability Score (multi-factor weighted scoring)
/// 2. Monte Carlo Simulation (1000 iterations)
/// 3. Historical Pattern Matching
/// 4. Assumption Stress Testing
/// 5. Dependency Risk Graph
/// 6. Project DNA Fingerprint
/// 7. Break-even & NPV prediction
/// </summary>
public static class AIEngine
{
    private static readonly Random Rng = new(42);

    // ─────────────────────────────────────────────────────────────────────────
    // MAIN ENTRY POINT
    // ─────────────────────────────────────────────────────────────────────────
    public static AnalysisResult Analyze(ProjectInput p)
    {
        var result = new AnalysisResult { ProjectId = p.Id };

        result.DNA                  = ComputeDNA(p);
        result.ViabilityScore       = ComputeViabilityScore(p, result.DNA);
        result.SuccessProbability   = ComputeSuccessProbability(p, result.ViabilityScore);
        result.EstimatedCostOverrunPercent = ComputeCostOverrun(p);
        result.EstimatedDelayPercent       = ComputeDelay(p);
        result.RiskItems            = ComputeRiskHeatmap(p);
        result.OverallRisk          = DetermineOverallRisk(result.ViabilityScore);
        result.MonteCarlo           = RunMonteCarlo(p, 1000);
        result.Pattern              = MatchHistoricalPattern(p);
        result.DependencyGraph      = BuildDependencyGraph(p);
        result.StressScenarios      = RunStressTests(p, result.ViabilityScore, result.SuccessProbability);
        result.BreakEvenMonth       = ComputeBreakEven(p);
        ComputeNPV(p, result);
        result.Recommendations      = GenerateRecommendations(p, result);
        result.Verdict              = GenerateVerdict(result);

        return result;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 1. PROJECT DNA
    // ─────────────────────────────────────────────────────────────────────────
    private static ProjectDNA ComputeDNA(ProjectInput p)
    {
        double budgetRatio = p.AvailableBudget > 0
            ? (double)(p.EstimatedCost / p.AvailableBudget)
            : 2.0;

        double orgStress = p.TotalOrgCapacity > 0
            ? (double)p.ActiveProjectsInOrg / p.TotalOrgCapacity * 100
            : 70;

        double seniorRatio = p.TeamSize > 0
            ? (double)p.SeniorExperts / p.TeamSize
            : 0.2;

        return new ProjectDNA
        {
            ComplexityIndex         = Clamp(p.TechComplexity * 10),
            FinancialAggressiveness = Clamp(budgetRatio * 50),
            ResourceIntensity       = Clamp((1 - seniorRatio) * 100),
            VendorDependencyRatio   = Clamp(p.HasSingleVendorDependency
                                        ? 80 + (10 - p.VendorReliabilityScore) * 2
                                        : (10 - p.VendorReliabilityScore) * 8),
            RiskFragilityIndex      = Clamp((p.TechComplexity + p.GeopoliticalRisk + p.SupplyChainRisk) / 3 * 10),
            OrganizationalStress    = Clamp(orgStress)
        };
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 2. VIABILITY SCORE (weighted multi-factor model)
    // ─────────────────────────────────────────────────────────────────────────
    private static double ComputeViabilityScore(ProjectInput p, ProjectDNA dna)
    {
        // Positive drivers
        double financial   = ScoreFinancial(p)  * 0.25;
        double team        = ScoreTeam(p)        * 0.20;
        double market      = ScoreMarket(p)      * 0.20;
        double vendor      = ScoreVendor(p)      * 0.15;
        double riskMgmt    = ScoreRisk(p)        * 0.10;
        double orgCap      = ScoreOrgCap(p)      * 0.10;

        double raw = financial + team + market + vendor + riskMgmt + orgCap;

        // Live mode penalty
        if (p.Status == ProjectStatus.InProgress && p.PercentComplete > 0)
        {
            double burnRate = p.PercentComplete > 0
                ? ((double)p.ActualCostToDate / (double)p.EstimatedCost) / (p.PercentComplete / 100)
                : 1.0;
            if (burnRate > 1.2) raw -= (burnRate - 1.0) * 15;
        }

        // DNA penalties
        raw -= dna.RiskFragilityIndex * 0.05;
        raw -= dna.OrganizationalStress * 0.03;

        return Clamp(raw);
    }

    private static double ScoreFinancial(ProjectInput p)
    {
        double ratio = p.AvailableBudget > 0
            ? (double)(p.AvailableBudget / p.EstimatedCost)
            : 0.5;
        double rev = p.ExpectedRevenue > 0
            ? (double)(p.ExpectedRevenue / p.EstimatedCost)
            : 0.8;
        return Clamp((ratio * 50) + (rev * 30) + (p.BreakEvenMonths < 36 ? 20 : p.BreakEvenMonths < 60 ? 10 : 0));
    }

    private static double ScoreTeam(ProjectInput p)
    {
        double size  = p.TeamSize >= 5 ? 40 : p.TeamSize * 8;
        double exp   = p.SeniorExperts > 0 ? (double)p.SeniorExperts / p.TeamSize * 60 : 10;
        return Clamp(size + exp);
    }

    private static double ScoreMarket(ProjectInput p)
    {
        double demand   = p.MarketDemandScore * 7;
        double regRisk  = (10 - p.RegulatoryRisk) * 5;
        double comp     = (10 - p.CompetitionIntensity) * 8;
        return Clamp(demand + regRisk + comp);
    }

    private static double ScoreVendor(ProjectInput p)
    {
        double rel  = p.VendorReliabilityScore * 7;
        double single = p.HasSingleVendorDependency ? -20 : 10;
        double count  = p.VendorCount > 3 ? 20 : p.VendorCount * 5;
        return Clamp(rel + single + count);
    }

    private static double ScoreRisk(ProjectInput p)
    {
        double tech  = (10 - p.TechComplexity)   * 4;
        double geo   = (10 - p.GeopoliticalRisk)  * 3;
        double supply= (10 - p.SupplyChainRisk)   * 3;
        return Clamp(tech + geo + supply);
    }

    private static double ScoreOrgCap(ProjectInput p)
    {
        if (p.TotalOrgCapacity == 0) return 50;
        double load = (double)p.ActiveProjectsInOrg / p.TotalOrgCapacity;
        return Clamp((1 - load) * 100);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 3. SUCCESS PROBABILITY (sigmoid-like transform)
    // ─────────────────────────────────────────────────────────────────────────
    private static double ComputeSuccessProbability(ProjectInput p, double viability)
    {
        // Sigmoid: maps viability 0–100 → probability 5–95%
        double x = (viability - 50) / 12.0;
        double sigmoid = 1.0 / (1.0 + Math.Exp(-x));
        double prob = sigmoid * 90 + 5;

        // Industry-specific correction
        prob += p.Industry switch
        {
            IndustryType.Software       =>  5,
            IndustryType.Finance        =>  3,
            IndustryType.Construction   => -5,
            IndustryType.Energy         => -3,
            _                           =>  0
        };

        return Clamp(prob);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 4. COST OVERRUN & DELAY PREDICTION
    // ─────────────────────────────────────────────────────────────────────────
    private static double ComputeCostOverrun(ProjectInput p)
    {
        double base_ = 8;
        base_ += p.TechComplexity * 2.5;
        base_ += p.SupplyChainRisk * 1.5;
        base_ += p.HasSingleVendorDependency ? 12 : 0;
        base_ += (10 - p.VendorReliabilityScore) * 1.2;
        if (p.AvailableBudget > 0)
            base_ += (double)(p.EstimatedCost / p.AvailableBudget - 1) * 10;
        base_ += p.GeopoliticalRisk * 0.8;
        return Math.Max(0, base_);
    }

    private static double ComputeDelay(ProjectInput p)
    {
        double base_ = 10;
        base_ += p.TechComplexity * 3;
        base_ += p.HasSingleVendorDependency ? 15 : 0;
        base_ += (10 - p.VendorReliabilityScore) * 1.5;
        base_ += p.SupplyChainRisk * 1.2;
        if (p.TotalOrgCapacity > 0)
            base_ += (double)p.ActiveProjectsInOrg / p.TotalOrgCapacity * 20;
        base_ += p.GeopoliticalRisk;
        return Math.Max(0, base_);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 5. RISK HEATMAP
    // ─────────────────────────────────────────────────────────────────────────
    private static List<RiskItem> ComputeRiskHeatmap(ProjectInput p)
    {
        var items = new List<RiskItem>
        {
            MakeRisk("Financial", "Budget Overrun",
                prob: p.EstimatedCost > p.AvailableBudget ? 0.7 : 0.3,
                impact: 0.8,
                "Add 15% contingency reserve; monthly cost tracking."),

            MakeRisk("Financial", "Revenue Shortfall",
                prob: p.MarketDemandScore < 5 ? 0.65 : 0.25,
                impact: 0.75,
                "Conduct pre-launch market validation studies."),

            MakeRisk("Technical", "Technology Complexity",
                prob: p.TechComplexity / 10,
                impact: p.TechComplexity / 10,
                "Prototype critical components; hire domain experts."),

            MakeRisk("Vendor", "Vendor Failure",
                prob: p.HasSingleVendorDependency ? 0.60 : (10 - p.VendorReliabilityScore) / 10,
                impact: 0.70,
                "Dual-source critical vendors; SLA-backed contracts."),

            MakeRisk("Resource", "Team Capacity Overload",
                p.TotalOrgCapacity > 0 ? (double)p.ActiveProjectsInOrg / p.TotalOrgCapacity * 0.9 : 0.5,
                0.65,
                "Hire dedicated resources; reduce parallel project load."),

            MakeRisk("Market", "Demand Volatility",
                prob: (10 - p.MarketDemandScore) / 14,
                impact: 0.60,
                "Agile scope management; phased delivery model."),

            MakeRisk("Regulatory", "Compliance Risk",
                prob: p.RegulatoryRisk / 10,
                impact: p.RegulatoryRisk / 12,
                "Engage regulatory consultant from day one."),

            MakeRisk("Operational", "Supply Chain Disruption",
                prob: p.SupplyChainRisk / 10,
                impact: p.SupplyChainRisk / 11,
                "Maintain safety stock; diversify suppliers."),

            MakeRisk("Geopolitical", "External Shock",
                prob: p.GeopoliticalRisk / 14,
                impact: p.GeopoliticalRisk / 12,
                "Scenario planning; currency/commodity hedging."),
        };

        // Set risk levels
        foreach (var item in items)
        {
            double score = item.Probability * item.Impact;
            item.Level = score >= 0.5 ? RiskLevel.Critical
                       : score >= 0.3 ? RiskLevel.High
                       : score >= 0.15 ? RiskLevel.Medium
                       : RiskLevel.Low;
        }

        return items.OrderByDescending(r => r.Probability * r.Impact).ToList();
    }

    private static RiskItem MakeRisk(string cat, string name, double prob, double impact, string mitigation)
        => new() { Category = cat, Name = name, Probability = Clamp01(prob), Impact = Clamp01(impact), Mitigation = mitigation };

    // ─────────────────────────────────────────────────────────────────────────
    // 6. MONTE CARLO SIMULATION
    // ─────────────────────────────────────────────────────────────────────────
    private static MonteCarloResult RunMonteCarlo(ProjectInput p, int iterations)
    {
        var costs = new List<double>(iterations);
        var times = new List<double>(iterations);
        var rois  = new List<double>(iterations);

        double baseCost = (double)p.EstimatedCost;
        double baseTime = p.TimelineDays;
        double baseRev  = (double)p.ExpectedRevenue;

        for (int i = 0; i < iterations; i++)
        {
            // Sample risk factors from triangular distributions
            double costMultiplier = 1.0
                + SampleTriangular(0, p.TechComplexity * 0.03, p.TechComplexity * 0.06)
                + SampleTriangular(0, p.SupplyChainRisk * 0.02, p.SupplyChainRisk * 0.04)
                + (p.HasSingleVendorDependency ? SampleTriangular(0, 0.08, 0.20) : 0)
                + SampleNormal(0, 0.05);

            double timeMultiplier = 1.0
                + SampleTriangular(0, p.TechComplexity * 0.04, p.TechComplexity * 0.08)
                + SampleTriangular(0, 0.05, 0.15)
                + SampleNormal(0, 0.07);

            double revMultiplier = 1.0
                + SampleNormal(0, 0.12)
                - (p.CompetitionIntensity * 0.01)
                - SampleTriangular(0, 0.02, p.MarketDemandScore < 5 ? 0.15 : 0.05);

            double finalCost = baseCost * Math.Max(0.8, costMultiplier);
            double finalTime = baseTime * Math.Max(0.9, timeMultiplier);
            double finalRev  = baseRev  * Math.Max(0.5, revMultiplier);
            double roi = baseCost > 0 ? (finalRev - finalCost) / finalCost * 100 : 0;

            costs.Add(finalCost);
            times.Add(finalTime);
            rois.Add(roi);
        }

        costs.Sort(); times.Sort(); rois.Sort();

        return new MonteCarloResult
        {
            Simulations      = iterations,
            P10FinalCost     = Percentile(costs, 10),
            P50FinalCost     = Percentile(costs, 50),
            P90FinalCost     = Percentile(costs, 90),
            P10CompletionDays= Percentile(times, 10),
            P50CompletionDays= Percentile(times, 50),
            P90CompletionDays= Percentile(times, 90),
            P10ROI           = Percentile(rois, 10),
            P50ROI           = Percentile(rois, 50),
            P90ROI           = Percentile(rois, 90),
            CostDistribution = SampleDistribution(costs, 20),
            TimeDistribution = SampleDistribution(times, 20)
        };
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 7. HISTORICAL PATTERN MATCHING
    // ─────────────────────────────────────────────────────────────────────────
    private static HistoricalPattern MatchHistoricalPattern(ProjectInput p)
    {
        // Simulated historical database statistics
        var db = new[] {
            new { ind=IndustryType.Manufacturing, minB=50.0, maxB=500.0, delay=42.0, overrun=28.0, success=58.0, n=247 },
            new { ind=IndustryType.Infrastructure, minB=200.0, maxB=5000.0, delay=65.0, overrun=45.0, success=48.0, n=183 },
            new { ind=IndustryType.Software, minB=10.0, maxB=200.0, delay=35.0, overrun=22.0, success=68.0, n=412 },
            new { ind=IndustryType.Healthcare, minB=100.0, maxB=1000.0, delay=30.0, overrun=18.0, success=72.0, n=156 },
            new { ind=IndustryType.Construction, minB=100.0, maxB=3000.0, delay=58.0, overrun=38.0, success=52.0, n=289 },
            new { ind=IndustryType.Energy, minB=500.0, maxB=10000.0, delay=70.0, overrun=52.0, success=44.0, n=94 },
            new { ind=IndustryType.Retail, minB=20.0, maxB=300.0, delay=25.0, overrun=15.0, success=74.0, n=318 },
            new { ind=IndustryType.Finance, minB=50.0, maxB=500.0, delay=20.0, overrun=12.0, success=78.0, n=201 },
            new { ind=IndustryType.Agriculture, minB=5.0, maxB=100.0, delay=38.0, overrun=24.0, success=61.0, n=134 },
            new { ind=IndustryType.Other, minB=10.0, maxB=1000.0, delay=40.0, overrun=26.0, success=60.0, n=175 },
        };

        var match = db.FirstOrDefault(d => d.ind == p.Industry)
                  ?? db.Last();

        // Adjust based on budget and timeline similarity
        double budget = (double)p.EstimatedCost;
        bool withinBudgetRange = budget >= match.minB && budget <= match.maxB;
        int projectsFound = withinBudgetRange ? match.n : (int)(match.n * 0.4);

        double teamFactor = p.TeamSize < 3 ? 1.3 : p.TeamSize > 20 ? 0.85 : 1.0;

        return new HistoricalPattern
        {
            SimilarProjectsFound = projectsFound,
            AvgDelayRate         = match.delay * teamFactor,
            AvgCostOverrunRate   = match.overrun * teamFactor,
            AvgSuccessRate       = match.success / teamFactor,
            MatchDescription     = $"{projectsFound} similar {p.Industry} projects analyzed. " +
                                   $"Budget range: ₹{match.minB:N0}L–₹{match.maxB:N0}L lakhs. " +
                                   $"Industry avg success rate: {match.success:F0}%."
        };
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 8. DEPENDENCY GRAPH
    // ─────────────────────────────────────────────────────────────────────────
    private static List<DependencyNode> BuildDependencyGraph(ProjectInput p)
    {
        var nodes = new List<DependencyNode>();

        // Core tasks
        nodes.Add(new DependencyNode { Name = "Project Initiation", Type = "Task", Dependents = 4, IsCritical = true, FragilityScore = 85 });
        nodes.Add(new DependencyNode { Name = "Requirements Finalization", Type = "Task", Dependents = 6, IsCritical = true, FragilityScore = 78 });
        nodes.Add(new DependencyNode { Name = "Resource Allocation", Type = "Resource", Dependents = 5, IsCritical = true, FragilityScore = p.TeamSize < 3 ? 90 : 55 });

        if (p.HasSingleVendorDependency)
            nodes.Add(new DependencyNode { Name = "Primary Vendor Delivery", Type = "Vendor", Dependents = 8, IsCritical = true, FragilityScore = 95 });
        else
            nodes.Add(new DependencyNode { Name = "Multi-Vendor Coordination", Type = "Vendor", Dependents = p.VendorCount, IsCritical = false, FragilityScore = 45 });

        nodes.Add(new DependencyNode { Name = "Regulatory Approval", Type = "External", Dependents = 5, IsCritical = p.RegulatoryRisk > 6, FragilityScore = p.RegulatoryRisk * 9 });
        nodes.Add(new DependencyNode { Name = "Design & Architecture", Type = "Task", Dependents = 7, IsCritical = true, FragilityScore = p.TechComplexity * 8 });
        nodes.Add(new DependencyNode { Name = "Core Development/Build", Type = "Task", Dependents = 4, IsCritical = true, FragilityScore = p.TechComplexity * 7 });
        nodes.Add(new DependencyNode { Name = "QA & Testing", Type = "Task", Dependents = 3, IsCritical = false, FragilityScore = 40 });
        nodes.Add(new DependencyNode { Name = "Market Launch", Type = "Task", Dependents = 0, IsCritical = false, FragilityScore = p.MarketDemandScore < 4 ? 80 : 30 });

        return nodes.OrderByDescending(n => n.FragilityScore).ToList();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 9. STRESS TESTS
    // ─────────────────────────────────────────────────────────────────────────
    private static List<StressScenario> RunStressTests(ProjectInput p, double baseViability, double baseSuccess)
    {
        return new List<StressScenario>
        {
            StressTest("Labor Productivity Drop (−10%)",
                "Team productivity drops by 10% due to attrition, rework, or absenteeism.",
                p, baseViability, baseSuccess, laborPenalty: 10),

            StressTest("Raw Material Cost Spike (+15%)",
                "Supply chain shock raises material/vendor costs by 15%.",
                p, baseViability, baseSuccess, costPenalty: 15),

            StressTest("Vendor Delay (+15 Days)",
                "Critical vendor delivery slips by 15 days, cascading into timeline.",
                p, baseViability, baseSuccess, timePenalty: 15),

            StressTest("Market Demand Drop (−20%)",
                "Post-launch market demand is 20% lower than projected.",
                p, baseViability, baseSuccess, marketPenalty: 20),

            StressTest("Regulatory Delay (+30 Days)",
                "Government approval delayed by 30 days; project on hold.",
                p, baseViability, baseSuccess, timePenalty: 30),

            StressTest("Combined Worst Case",
                "Simultaneous: −10% labor, +15% cost, +30 day delay, −10% demand.",
                p, baseViability, baseSuccess, laborPenalty: 10, costPenalty: 15, timePenalty: 30, marketPenalty: 10),
        };
    }

    private static StressScenario StressTest(string name, string desc, ProjectInput p,
        double baseViability, double baseSuccess,
        double laborPenalty = 0, double costPenalty = 0,
        double timePenalty = 0, double marketPenalty = 0)
    {
        // Calculate stress impact
        double impact = 0;
        impact += laborPenalty * 0.35;
        impact += costPenalty  * 0.25;
        impact += timePenalty  * 0.15;
        impact += marketPenalty* 0.20;

        // Extra penalty if already fragile
        if (p.HasSingleVendorDependency) impact *= 1.25;
        if (p.TechComplexity > 7)        impact *= 1.15;

        double newViability = Clamp(baseViability - impact);
        double newSuccess   = Clamp(baseSuccess   - impact * 0.8);

        return new StressScenario
        {
            Name = name,
            Description = desc,
            NewViabilityScore = newViability,
            NewSuccessProbability = newSuccess,
            ImpactDelta = -(impact),
            ResultRisk  = DetermineOverallRisk(newViability)
        };
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 10. FINANCIAL ANALYSIS
    // ─────────────────────────────────────────────────────────────────────────
    private static double ComputeBreakEven(ProjectInput p)
    {
        if (p.ExpectedRevenue <= 0) return 999;
        double monthlyRevenue = (double)p.ExpectedRevenue / 12;
        double monthlyCost    = (double)p.EstimatedCost / p.TimelineDays * 30;
        if (monthlyRevenue <= monthlyCost) return 999;
        return (double)p.EstimatedCost / (monthlyRevenue - monthlyCost);
    }

    private static void ComputeNPV(ProjectInput p, AnalysisResult r)
    {
        double discountRate = 0.12; // 12% discount rate
        double baseCost  = (double)p.EstimatedCost;
        double baseRev   = (double)p.ExpectedRevenue;
        int years        = Math.Max(1, p.BreakEvenMonths / 12 + 2);

        r.NPVMid  = CalculateNPV(baseRev,       baseCost,       discountRate, years);
        r.NPVLow  = CalculateNPV(baseRev * 0.75, baseCost * 1.20, discountRate, years);
        r.NPVHigh = CalculateNPV(baseRev * 1.20, baseCost * 0.90, discountRate, years);
    }

    private static double CalculateNPV(double revenue, double cost, double rate, int years)
    {
        double npv = -cost;
        double annualCashFlow = revenue / years;
        for (int t = 1; t <= years; t++)
            npv += annualCashFlow / Math.Pow(1 + rate, t);
        return npv;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 11. RECOMMENDATIONS & VERDICT
    // ─────────────────────────────────────────────────────────────────────────
    private static List<string> GenerateRecommendations(ProjectInput p, AnalysisResult r)
    {
        var recs = new List<string>();

        if (p.HasSingleVendorDependency)
            recs.Add("🔴 CRITICAL: Diversify vendor base immediately. Single-vendor dependency creates high fragility (fragility score: 95/100).");

        if (p.AvailableBudget < p.EstimatedCost)
            recs.Add($"⚠ Budget gap of ₹{(p.EstimatedCost - p.AvailableBudget):N0}L detected. Secure additional funding or descope to fit budget.");

        if (p.TotalOrgCapacity > 0 && (double)p.ActiveProjectsInOrg / p.TotalOrgCapacity > 0.8)
            recs.Add("⚠ Organizational capacity overload risk: HIGH. Consider deferring lower-priority projects.");

        if (p.SeniorExperts < 2)
            recs.Add("⚠ Insufficient senior expertise on team. Add minimum 2 senior resources to reduce execution risk.");

        if (p.VendorReliabilityScore < 5)
            recs.Add("🔴 Vendor reliability score is below acceptable threshold. Renegotiate SLAs or replace vendors.");

        if (p.TechComplexity > 7)
            recs.Add("🔴 High technical complexity (>7). Prototype critical modules before committing full budget.");

        if (r.EstimatedCostOverrunPercent > 25)
            recs.Add($"⚠ Model predicts {r.EstimatedCostOverrunPercent:F0}% cost overrun. Add contingency reserve of at least 20%.");

        if (r.BreakEvenMonth > 60)
            recs.Add("⚠ Break-even predicted beyond 5 years. Reassess revenue model or negotiate upfront revenue commitments.");

        if (p.MarketDemandScore < 4)
            recs.Add("🔴 Low market demand score. Conduct primary market research before investment approval.");

        if (r.ViabilityScore >= 75)
            recs.Add("✅ Project shows strong viability. Proceed with standard governance and quarterly risk reviews.");

        if (r.ViabilityScore >= 60 && r.ViabilityScore < 75)
            recs.Add("✅ Project is viable with moderate risk. Address flagged issues before board approval.");

        if (r.MonteCarlo.P90FinalCost > (double)p.AvailableBudget * 1.1)
            recs.Add($"⚠ Monte Carlo P90 scenario shows cost of ₹{r.MonteCarlo.P90FinalCost:N0}L — exceeds available budget at risk threshold.");

        recs.Add($"📊 Historical Pattern: Similar {p.Industry} projects show {r.Pattern.AvgDelayRate:F0}% average delay. Build schedule buffer accordingly.");

        return recs;
    }

    private static string GenerateVerdict(AnalysisResult r)
    {
        if (r.ViabilityScore >= 80) return "STRONG GO — High viability with manageable risks. Recommend board approval.";
        if (r.ViabilityScore >= 65) return "CONDITIONAL GO — Viable with conditions. Address critical risks before approval.";
        if (r.ViabilityScore >= 50) return "CAUTION — Borderline viability. Significant restructuring recommended.";
        if (r.ViabilityScore >= 35) return "NO-GO (REVISE) — Low viability. Fundamental redesign of scope, budget, or team required.";
        return "HARD NO-GO — Unacceptable risk profile. Do not invest without major restructuring.";
    }

    private static RiskLevel DetermineOverallRisk(double viability)
        => viability >= 70 ? RiskLevel.Low
         : viability >= 55 ? RiskLevel.Medium
         : viability >= 40 ? RiskLevel.High
         : RiskLevel.Critical;

    // ─────────────────────────────────────────────────────────────────────────
    // STATISTICAL HELPERS
    // ─────────────────────────────────────────────────────────────────────────
    private static double SampleNormal(double mean, double std)
    {
        double u1 = 1.0 - Rng.NextDouble();
        double u2 = 1.0 - Rng.NextDouble();
        double z  = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        return mean + std * z;
    }

    private static double SampleTriangular(double lo, double mode, double hi)
    {
        double u = Rng.NextDouble();
        double f = (mode - lo) / (hi - lo);
        return u < f
            ? lo + Math.Sqrt(u * (hi - lo) * (mode - lo))
            : hi - Math.Sqrt((1 - u) * (hi - lo) * (hi - mode));
    }

    private static double Percentile(List<double> sorted, int pct)
    {
        int idx = (int)Math.Ceiling(pct / 100.0 * sorted.Count) - 1;
        return sorted[Math.Max(0, Math.Min(idx, sorted.Count - 1))];
    }

    private static List<double> SampleDistribution(List<double> sorted, int buckets)
    {
        var result = new List<double>();
        for (int i = 0; i < buckets; i++)
        {
            int idx = (int)((double)i / buckets * sorted.Count);
            result.Add(sorted[Math.Min(idx, sorted.Count - 1)]);
        }
        return result;
    }

    private static double Clamp(double v, double min = 0, double max = 100) => Math.Max(min, Math.Min(max, v));
    private static double Clamp01(double v) => Math.Max(0, Math.Min(1, v));
}
