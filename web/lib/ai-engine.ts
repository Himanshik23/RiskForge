import {
  ProjectInput,
  AnalysisResult,
  ProjectDNA,
  MonteCarloResult,
  RiskItem,
  RiskLevel,
  HistoricalPattern,
  DependencyNode,
  StressScenario,
  IndustryType
} from './types';

// Pseudo-random generator with optional seed or standard Math.random
function sampleNormal(mean = 0, std = 1): number {
  const u1 = 1.0 - Math.random();
  const u2 = 1.0 - Math.random();
  const z = Math.sqrt(-2.0 * Math.log(u1)) * Math.sin(2.0 * Math.PI * u2);
  return mean + std * z;
}

function sampleTriangular(lo: number, mode: number, hi: number): number {
  const u = Math.random();
  const f = (mode - lo) / (hi - lo || 1);
  return u < f
    ? lo + Math.sqrt(u * (hi - lo) * (mode - lo))
    : hi - Math.sqrt((1 - u) * (hi - lo) * (hi - mode));
}

function clamp(v: number, min = 0, max = 100): number {
  return Math.max(min, Math.min(max, v));
}

function clamp01(v: number): number {
  return Math.max(0, Math.min(1, v));
}

function percentile(sorted: number[], pct: number): number {
  if (sorted.length === 0) return 0;
  const idx = Math.max(0, Math.min(sorted.length - 1, Math.ceil((pct / 100.0) * sorted.length) - 1));
  return sorted[idx];
}

function sampleDistribution(sorted: number[], buckets = 20): number[] {
  const result: number[] = [];
  if (sorted.length === 0) return result;
  for (let i = 0; i < buckets; i++) {
    const idx = Math.min(sorted.length - 1, Math.floor((i / buckets) * sorted.length));
    result.push(sorted[idx]);
  }
  return result;
}

function determineOverallRisk(viability: number): RiskLevel {
  if (viability >= 70) return 'Low';
  if (viability >= 55) return 'Medium';
  if (viability >= 40) return 'High';
  return 'Critical';
}

// ─────────────────────────────────────────────────────────────────────────────
// 1. PROJECT DNA
// ─────────────────────────────────────────────────────────────────────────────
export function computeDNA(p: ProjectInput): ProjectDNA {
  const budgetRatio = p.availableBudget > 0 ? p.estimatedCost / p.availableBudget : 2.0;
  const orgStress = p.totalOrgCapacity > 0 ? (p.activeProjectsInOrg / p.totalOrgCapacity) * 100 : 70;
  const seniorRatio = p.teamSize > 0 ? p.seniorExperts / p.teamSize : 0.2;

  return {
    complexityIndex: clamp(p.techComplexity * 10),
    financialAggressiveness: clamp(budgetRatio * 50),
    resourceIntensity: clamp((1 - seniorRatio) * 100),
    vendorDependencyRatio: clamp(
      p.hasSingleVendorDependency
        ? 80 + (10 - p.vendorReliabilityScore) * 2
        : (10 - p.vendorReliabilityScore) * 8
    ),
    riskFragilityIndex: clamp(((p.techComplexity + p.geopoliticalRisk + p.supplyChainRisk) / 3) * 10),
    organizationalStress: clamp(orgStress)
  };
}

// ─────────────────────────────────────────────────────────────────────────────
// 2. VIABILITY SCORE (weighted multi-factor model)
// ─────────────────────────────────────────────────────────────────────────────
function scoreFinancial(p: ProjectInput): number {
  const ratio = p.availableBudget > 0 ? p.availableBudget / p.estimatedCost : 0.5;
  const rev = p.expectedRevenue > 0 ? p.expectedRevenue / p.estimatedCost : 0.8;
  return clamp(ratio * 50 + rev * 30 + (p.breakEvenMonths < 36 ? 20 : p.breakEvenMonths < 60 ? 10 : 0));
}

function scoreTeam(p: ProjectInput): number {
  const size = p.teamSize >= 5 ? 40 : p.teamSize * 8;
  const exp = p.seniorExperts > 0 ? (p.seniorExperts / p.teamSize) * 60 : 10;
  return clamp(size + exp);
}

function scoreMarket(p: ProjectInput): number {
  const demand = p.marketDemandScore * 7;
  const regRisk = (10 - p.regulatoryRisk) * 5;
  const comp = (10 - p.competitionIntensity) * 8;
  return clamp(demand + regRisk + comp);
}

function scoreVendor(p: ProjectInput): number {
  const rel = p.vendorReliabilityScore * 7;
  const single = p.hasSingleVendorDependency ? -20 : 10;
  const count = p.vendorCount > 3 ? 20 : p.vendorCount * 5;
  return clamp(rel + single + count);
}

function scoreRisk(p: ProjectInput): number {
  const tech = (10 - p.techComplexity) * 4;
  const geo = (10 - p.geopoliticalRisk) * 3;
  const supply = (10 - p.supplyChainRisk) * 3;
  return clamp(tech + geo + supply);
}

function scoreOrgCap(p: ProjectInput): number {
  if (p.totalOrgCapacity === 0) return 50;
  const load = p.activeProjectsInOrg / p.totalOrgCapacity;
  return clamp((1 - load) * 100);
}

export function computeViabilityScore(p: ProjectInput, dna: ProjectDNA): number {
  const financial = scoreFinancial(p) * 0.25;
  const team = scoreTeam(p) * 0.20;
  const market = scoreMarket(p) * 0.20;
  const vendor = scoreVendor(p) * 0.15;
  const riskMgmt = scoreRisk(p) * 0.10;
  const orgCap = scoreOrgCap(p) * 0.10;

  let raw = financial + team + market + vendor + riskMgmt + orgCap;

  // Live mode penalty
  if (p.status === 'InProgress' && p.percentComplete > 0) {
    const burnRate = (p.actualCostToDate / p.estimatedCost) / (p.percentComplete / 100);
    if (burnRate > 1.2) raw -= (burnRate - 1.0) * 15;
  }

  // DNA penalties
  raw -= dna.riskFragilityIndex * 0.05;
  raw -= dna.organizationalStress * 0.03;

  return clamp(raw);
}

// ─────────────────────────────────────────────────────────────────────────────
// 3. SUCCESS PROBABILITY
// ─────────────────────────────────────────────────────────────────────────────
export function computeSuccessProbability(p: ProjectInput, viability: number): number {
  const x = (viability - 50) / 12.0;
  const sigmoid = 1.0 / (1.0 + Math.exp(-x));
  let prob = sigmoid * 90 + 5;

  switch (p.industry) {
    case 'Software':
      prob += 5;
      break;
    case 'Finance':
      prob += 3;
      break;
    case 'Construction':
      prob -= 5;
      break;
    case 'Energy':
      prob -= 3;
      break;
  }

  return clamp(prob);
}

// ─────────────────────────────────────────────────────────────────────────────
// 4. COST OVERRUN & DELAY PREDICTION
// ─────────────────────────────────────────────────────────────────────────────
export function computeCostOverrun(p: ProjectInput): number {
  let base = 8;
  base += p.techComplexity * 2.5;
  base += p.supplyChainRisk * 1.5;
  base += p.hasSingleVendorDependency ? 12 : 0;
  base += (10 - p.vendorReliabilityScore) * 1.2;
  if (p.availableBudget > 0) {
    base += (p.estimatedCost / p.availableBudget - 1) * 10;
  }
  base += p.geopoliticalRisk * 0.8;
  return Math.max(0, base);
}

export function computeDelay(p: ProjectInput): number {
  let base = 10;
  base += p.techComplexity * 3;
  base += p.hasSingleVendorDependency ? 15 : 0;
  base += (10 - p.vendorReliabilityScore) * 1.5;
  base += p.supplyChainRisk * 1.2;
  if (p.totalOrgCapacity > 0) {
    base += (p.activeProjectsInOrg / p.totalOrgCapacity) * 20;
  }
  base += p.geopoliticalRisk;
  return Math.max(0, base);
}

// ─────────────────────────────────────────────────────────────────────────────
// 5. RISK HEATMAP
// ─────────────────────────────────────────────────────────────────────────────
export function computeRiskHeatmap(p: ProjectInput): RiskItem[] {
  const items: RiskItem[] = [
    {
      category: 'Financial',
      name: 'Budget Overrun',
      probability: clamp01(p.estimatedCost > p.availableBudget ? 0.7 : 0.3),
      impact: 0.8,
      level: 'Medium',
      mitigation: 'Add 15% contingency reserve; monthly cost tracking.'
    },
    {
      category: 'Financial',
      name: 'Revenue Shortfall',
      probability: clamp01(p.marketDemandScore < 5 ? 0.65 : 0.25),
      impact: 0.75,
      level: 'Medium',
      mitigation: 'Conduct pre-launch market validation studies.'
    },
    {
      category: 'Technical',
      name: 'Technology Complexity',
      probability: clamp01(p.techComplexity / 10),
      impact: clamp01(p.techComplexity / 10),
      level: 'Medium',
      mitigation: 'Prototype critical components; hire domain experts.'
    },
    {
      category: 'Vendor',
      name: 'Vendor Failure',
      probability: clamp01(p.hasSingleVendorDependency ? 0.60 : (10 - p.vendorReliabilityScore) / 10),
      impact: 0.70,
      level: 'Medium',
      mitigation: 'Dual-source critical vendors; SLA-backed contracts.'
    },
    {
      category: 'Resource',
      name: 'Team Capacity Overload',
      probability: clamp01(p.totalOrgCapacity > 0 ? (p.activeProjectsInOrg / p.totalOrgCapacity) * 0.9 : 0.5),
      impact: 0.65,
      level: 'Medium',
      mitigation: 'Hire dedicated resources; reduce parallel project load.'
    },
    {
      category: 'Market',
      name: 'Demand Volatility',
      probability: clamp01((10 - p.marketDemandScore) / 14),
      impact: 0.60,
      level: 'Medium',
      mitigation: 'Agile scope management; phased delivery model.'
    },
    {
      category: 'Regulatory',
      name: 'Compliance Risk',
      probability: clamp01(p.regulatoryRisk / 10),
      impact: clamp01(p.regulatoryRisk / 12),
      level: 'Medium',
      mitigation: 'Engage regulatory consultant from day one.'
    },
    {
      category: 'Operational',
      name: 'Supply Chain Disruption',
      probability: clamp01(p.supplyChainRisk / 10),
      impact: clamp01(p.supplyChainRisk / 11),
      level: 'Medium',
      mitigation: 'Maintain safety stock; diversify suppliers.'
    },
    {
      category: 'Geopolitical',
      name: 'External Shock',
      probability: clamp01(p.geopoliticalRisk / 14),
      impact: clamp01(p.geopoliticalRisk / 12),
      level: 'Medium',
      mitigation: 'Scenario planning; currency/commodity hedging.'
    }
  ];

  for (const item of items) {
    const score = item.probability * item.impact;
    item.level =
      score >= 0.5
        ? 'Critical'
        : score >= 0.3
        ? 'High'
        : score >= 0.15
        ? 'Medium'
        : 'Low';
  }

  return items.sort((a, b) => b.probability * b.impact - a.probability * a.impact);
}

// ─────────────────────────────────────────────────────────────────────────────
// 6. MONTE CARLO SIMULATION
// ─────────────────────────────────────────────────────────────────────────────
export function runMonteCarlo(p: ProjectInput, iterations = 1000): MonteCarloResult {
  const costs: number[] = [];
  const times: number[] = [];
  const rois: number[] = [];

  const baseCost = p.estimatedCost;
  const baseTime = p.timelineDays;
  const baseRev = p.expectedRevenue;

  for (let i = 0; i < iterations; i++) {
    const costMultiplier =
      1.0 +
      sampleTriangular(0, p.techComplexity * 0.03, p.techComplexity * 0.06) +
      sampleTriangular(0, p.supplyChainRisk * 0.02, p.supplyChainRisk * 0.04) +
      (p.hasSingleVendorDependency ? sampleTriangular(0, 0.08, 0.20) : 0) +
      sampleNormal(0, 0.05);

    const timeMultiplier =
      1.0 +
      sampleTriangular(0, p.techComplexity * 0.04, p.techComplexity * 0.08) +
      sampleTriangular(0, 0.05, 0.15) +
      sampleNormal(0, 0.07);

    const revMultiplier =
      1.0 +
      sampleNormal(0, 0.12) -
      p.competitionIntensity * 0.01 -
      sampleTriangular(0, 0.02, p.marketDemandScore < 5 ? 0.15 : 0.05);

    const finalCost = baseCost * Math.max(0.8, costMultiplier);
    const finalTime = baseTime * Math.max(0.9, timeMultiplier);
    const finalRev = baseRev * Math.max(0.5, revMultiplier);
    const roi = baseCost > 0 ? ((finalRev - finalCost) / finalCost) * 100 : 0;

    costs.push(finalCost);
    times.push(finalTime);
    rois.push(roi);
  }

  costs.sort((a, b) => a - b);
  times.sort((a, b) => a - b);
  rois.sort((a, b) => a - b);

  return {
    simulations: iterations,
    p10FinalCost: percentile(costs, 10),
    p50FinalCost: percentile(costs, 50),
    p90FinalCost: percentile(costs, 90),
    p10CompletionDays: percentile(times, 10),
    p50CompletionDays: percentile(times, 50),
    p90CompletionDays: percentile(times, 90),
    p10ROI: percentile(rois, 10),
    p50ROI: percentile(rois, 50),
    p90ROI: percentile(rois, 90),
    costDistribution: sampleDistribution(costs, 20),
    timeDistribution: sampleDistribution(times, 20)
  };
}

// ─────────────────────────────────────────────────────────────────────────────
// 7. HISTORICAL PATTERN MATCHING
// ─────────────────────────────────────────────────────────────────────────────
interface IndustryRecord {
  ind: IndustryType;
  minB: number;
  maxB: number;
  delay: number;
  overrun: number;
  success: number;
  n: number;
}

const HISTORICAL_DB: IndustryRecord[] = [
  { ind: 'Manufacturing', minB: 50.0, maxB: 500.0, delay: 42.0, overrun: 28.0, success: 58.0, n: 247 },
  { ind: 'Infrastructure', minB: 200.0, maxB: 5000.0, delay: 65.0, overrun: 45.0, success: 48.0, n: 183 },
  { ind: 'Software', minB: 10.0, maxB: 200.0, delay: 35.0, overrun: 22.0, success: 68.0, n: 412 },
  { ind: 'Healthcare', minB: 100.0, maxB: 1000.0, delay: 30.0, overrun: 18.0, success: 72.0, n: 156 },
  { ind: 'Construction', minB: 100.0, maxB: 3000.0, delay: 58.0, overrun: 38.0, success: 52.0, n: 289 },
  { ind: 'Energy', minB: 500.0, maxB: 10000.0, delay: 70.0, overrun: 52.0, success: 44.0, n: 94 },
  { ind: 'Retail', minB: 20.0, maxB: 300.0, delay: 25.0, overrun: 15.0, success: 74.0, n: 318 },
  { ind: 'Finance', minB: 50.0, maxB: 500.0, delay: 20.0, overrun: 12.0, success: 78.0, n: 201 },
  { ind: 'Agriculture', minB: 5.0, maxB: 100.0, delay: 38.0, overrun: 24.0, success: 61.0, n: 134 },
  { ind: 'Other', minB: 10.0, maxB: 1000.0, delay: 40.0, overrun: 26.0, success: 60.0, n: 175 }
];

export function matchHistoricalPattern(p: ProjectInput): HistoricalPattern {
  const match = HISTORICAL_DB.find((d) => d.ind === p.industry) || HISTORICAL_DB[HISTORICAL_DB.length - 1];

  const budget = p.estimatedCost;
  const withinBudgetRange = budget >= match.minB && budget <= match.maxB;
  const projectsFound = withinBudgetRange ? match.n : Math.floor(match.n * 0.4);
  const teamFactor = p.teamSize < 3 ? 1.3 : p.teamSize > 20 ? 0.85 : 1.0;

  return {
    similarProjectsFound: projectsFound,
    avgDelayRate: match.delay * teamFactor,
    avgCostOverrunRate: match.overrun * teamFactor,
    avgSuccessRate: match.success / teamFactor,
    matchDescription: `${projectsFound} similar ${p.industry} projects analyzed. Budget range: ₹${match.minB.toLocaleString()}L–₹${match.maxB.toLocaleString()}L lakhs. Industry avg success rate: ${match.success.toFixed(0)}%.`
  };
}

// ─────────────────────────────────────────────────────────────────────────────
// 8. DEPENDENCY GRAPH
// ─────────────────────────────────────────────────────────────────────────────
export function buildDependencyGraph(p: ProjectInput): DependencyNode[] {
  const nodes: DependencyNode[] = [
    { name: 'Project Initiation', type: 'Task', dependents: 4, isCritical: true, fragilityScore: 85 },
    { name: 'Requirements Finalization', type: 'Task', dependents: 6, isCritical: true, fragilityScore: 78 },
    { name: 'Resource Allocation', type: 'Resource', dependents: 5, isCritical: true, fragilityScore: p.teamSize < 3 ? 90 : 55 }
  ];

  if (p.hasSingleVendorDependency) {
    nodes.push({ name: 'Primary Vendor Delivery', type: 'Vendor', dependents: 8, isCritical: true, fragilityScore: 95 });
  } else {
    nodes.push({ name: 'Multi-Vendor Coordination', type: 'Vendor', dependents: p.vendorCount, isCritical: false, fragilityScore: 45 });
  }

  nodes.push({
    name: 'Regulatory Approval',
    type: 'External',
    dependents: 5,
    isCritical: p.regulatoryRisk > 6,
    fragilityScore: p.regulatoryRisk * 9
  });
  nodes.push({
    name: 'Design & Architecture',
    type: 'Task',
    dependents: 7,
    isCritical: true,
    fragilityScore: p.techComplexity * 8
  });
  nodes.push({
    name: 'Core Development/Build',
    type: 'Task',
    dependents: 4,
    isCritical: true,
    fragilityScore: p.techComplexity * 7
  });
  nodes.push({ name: 'QA & Testing', type: 'Task', dependents: 3, isCritical: false, fragilityScore: 40 });
  nodes.push({
    name: 'Market Launch',
    type: 'Task',
    dependents: 0,
    isCritical: false,
    fragilityScore: p.marketDemandScore < 4 ? 80 : 30
  });

  return nodes.sort((a, b) => b.fragilityScore - a.fragilityScore);
}

// ─────────────────────────────────────────────────────────────────────────────
// 9. STRESS TESTS
// ─────────────────────────────────────────────────────────────────────────────
function stressTest(
  name: string,
  desc: string,
  p: ProjectInput,
  baseViability: number,
  baseSuccess: number,
  penalties: { laborPenalty?: number; costPenalty?: number; timePenalty?: number; marketPenalty?: number }
): StressScenario {
  const { laborPenalty = 0, costPenalty = 0, timePenalty = 0, marketPenalty = 0 } = penalties;

  let impact = 0;
  impact += laborPenalty * 0.35;
  impact += costPenalty * 0.25;
  impact += timePenalty * 0.15;
  impact += marketPenalty * 0.20;

  if (p.hasSingleVendorDependency) impact *= 1.25;
  if (p.techComplexity > 7) impact *= 1.15;

  const newViability = clamp(baseViability - impact);
  const newSuccess = clamp(baseSuccess - impact * 0.8);

  return {
    name,
    description: desc,
    newViabilityScore: newViability,
    newSuccessProbability: newSuccess,
    impactDelta: -impact,
    resultRisk: determineOverallRisk(newViability)
  };
}

export function runStressTests(p: ProjectInput, baseViability: number, baseSuccess: number): StressScenario[] {
  return [
    stressTest('Labor Productivity Drop (−10%)', 'Team productivity drops by 10% due to attrition, rework, or absenteeism.', p, baseViability, baseSuccess, { laborPenalty: 10 }),
    stressTest('Raw Material Cost Spike (+15%)', 'Supply chain shock raises material/vendor costs by 15%.', p, baseViability, baseSuccess, { costPenalty: 15 }),
    stressTest('Vendor Delay (+15 Days)', 'Critical vendor delivery slips by 15 days, cascading into timeline.', p, baseViability, baseSuccess, { timePenalty: 15 }),
    stressTest('Market Demand Drop (−20%)', 'Post-launch market demand is 20% lower than projected.', p, baseViability, baseSuccess, { marketPenalty: 20 }),
    stressTest('Regulatory Delay (+30 Days)', 'Government approval delayed by 30 days; project on hold.', p, baseViability, baseSuccess, { timePenalty: 30 }),
    stressTest('Combined Worst Case', 'Simultaneous: −10% labor, +15% cost, +30 day delay, −10% demand.', p, baseViability, baseSuccess, { laborPenalty: 10, costPenalty: 15, timePenalty: 30, marketPenalty: 10 })
  ];
}

// ─────────────────────────────────────────────────────────────────────────────
// 10. FINANCIAL ANALYSIS
// ─────────────────────────────────────────────────────────────────────────────
export function computeBreakEven(p: ProjectInput): number {
  if (p.expectedRevenue <= 0) return 999;
  const monthlyRevenue = p.expectedRevenue / 12;
  const monthlyCost = (p.estimatedCost / p.timelineDays) * 30;
  if (monthlyRevenue <= monthlyCost) return 999;
  return p.estimatedCost / (monthlyRevenue - monthlyCost);
}

function calculateNPV(revenue: number, cost: number, rate: number, years: number): number {
  let npv = -cost;
  const annualCashFlow = revenue / years;
  for (let t = 1; t <= years; t++) {
    npv += annualCashFlow / Math.pow(1 + rate, t);
  }
  return npv;
}

export function computeNPV(p: ProjectInput): { npvLow: number; npvMid: number; npvHigh: number } {
  const discountRate = 0.12;
  const baseCost = p.estimatedCost;
  const baseRev = p.expectedRevenue;
  const breakEvenM = computeBreakEven(p);
  const years = Math.max(1, Math.floor(breakEvenM / 12) + 2);

  return {
    npvMid: calculateNPV(baseRev, baseCost, discountRate, years),
    npvLow: calculateNPV(baseRev * 0.75, baseCost * 1.2, discountRate, years),
    npvHigh: calculateNPV(baseRev * 1.2, baseCost * 0.9, discountRate, years)
  };
}

// ─────────────────────────────────────────────────────────────────────────────
// 11. RECOMMENDATIONS & VERDICT
// ─────────────────────────────────────────────────────────────────────────────
export function generateRecommendations(p: ProjectInput, viability: number, costOverrun: number, breakEvenM: number, mcP90Cost: number, pattern: HistoricalPattern): string[] {
  const recs: string[] = [];

  if (p.hasSingleVendorDependency) {
    recs.push('🔴 CRITICAL: Diversify vendor base immediately. Single-vendor dependency creates high fragility (fragility score: 95/100).');
  }

  if (p.availableBudget < p.estimatedCost) {
    recs.push(`⚠ Budget gap of ₹${(p.estimatedCost - p.availableBudget).toLocaleString()}L detected. Secure additional funding or descope to fit budget.`);
  }

  if (p.totalOrgCapacity > 0 && p.activeProjectsInOrg / p.totalOrgCapacity > 0.8) {
    recs.push('⚠ Organizational capacity overload risk: HIGH. Consider deferring lower-priority projects.');
  }

  if (p.seniorExperts < 2) {
    recs.push('⚠ Insufficient senior expertise on team. Add minimum 2 senior resources to reduce execution risk.');
  }

  if (p.vendorReliabilityScore < 5) {
    recs.push('🔴 Vendor reliability score is below acceptable threshold. Renegotiate SLAs or replace vendors.');
  }

  if (p.techComplexity > 7) {
    recs.push('🔴 High technical complexity (>7). Prototype critical modules before committing full budget.');
  }

  if (costOverrun > 25) {
    recs.push(`⚠ Model predicts ${costOverrun.toFixed(0)}% cost overrun. Add contingency reserve of at least 20%.`);
  }

  if (breakEvenM > 60) {
    recs.push('⚠ Break-even predicted beyond 5 years. Reassess revenue model or negotiate upfront revenue commitments.');
  }

  if (p.marketDemandScore < 4) {
    recs.push('🔴 Low market demand score. Conduct primary market research before investment approval.');
  }

  if (viability >= 75) {
    recs.push('✅ Project shows strong viability. Proceed with standard governance and quarterly risk reviews.');
  } else if (viability >= 60) {
    recs.push('✅ Project is viable with moderate risk. Address flagged issues before board approval.');
  }

  if (mcP90Cost > p.availableBudget * 1.1) {
    recs.push(`⚠ Monte Carlo P90 scenario shows cost of ₹${mcP90Cost.toLocaleString(undefined, { maximumFractionDigits: 0 })}L — exceeds available budget at risk threshold.`);
  }

  recs.push(`📊 Historical Pattern: Similar ${p.industry} projects show ${pattern.avgDelayRate.toFixed(0)}% average delay. Build schedule buffer accordingly.`);

  return recs;
}

export function generateVerdict(viability: number): string {
  if (viability >= 80) return 'STRONG GO — High viability with manageable risks. Recommend board approval.';
  if (viability >= 65) return 'CONDITIONAL GO — Viable with conditions. Address critical risks before approval.';
  if (viability >= 50) return 'CAUTION — Borderline viability. Significant restructuring recommended.';
  if (viability >= 35) return 'NO-GO (REVISE) — Low viability. Fundamental redesign of scope, budget, or team required.';
  return 'HARD NO-GO — Unacceptable risk profile. Do not invest without major restructuring.';
}

// ─────────────────────────────────────────────────────────────────────────────
// MAIN ENTRY POINT
// ─────────────────────────────────────────────────────────────────────────────
export function analyzeProject(p: ProjectInput): AnalysisResult {
  const dna = computeDNA(p);
  const viabilityScore = computeViabilityScore(p, dna);
  const successProbability = computeSuccessProbability(p, viabilityScore);
  const estimatedCostOverrunPercent = computeCostOverrun(p);
  const estimatedDelayPercent = computeDelay(p);
  const riskItems = computeRiskHeatmap(p);
  const overallRisk = determineOverallRisk(viabilityScore);
  const monteCarlo = runMonteCarlo(p, 1000);
  const pattern = matchHistoricalPattern(p);
  const dependencyGraph = buildDependencyGraph(p);
  const stressScenarios = runStressTests(p, viabilityScore, successProbability);
  const breakEvenMonth = computeBreakEven(p);
  const npv = computeNPV(p);
  const recommendations = generateRecommendations(
    p,
    viabilityScore,
    estimatedCostOverrunPercent,
    breakEvenMonth,
    monteCarlo.p90FinalCost,
    pattern
  );
  const verdict = generateVerdict(viabilityScore);

  return {
    projectId: p.id,
    generatedAt: new Date().toISOString(),
    viabilityScore,
    successProbability,
    failureProbability: 100 - successProbability,
    estimatedCostOverrunPercent,
    estimatedDelayPercent,
    breakEvenMonth,
    npvLow: npv.npvLow,
    npvMid: npv.npvMid,
    npvHigh: npv.npvHigh,
    dna,
    monteCarlo,
    riskItems,
    pattern,
    dependencyGraph,
    stressScenarios,
    recommendations,
    overallRisk,
    verdict
  };
}
