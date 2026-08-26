export type IndustryType =
  | 'Manufacturing'
  | 'Infrastructure'
  | 'Software'
  | 'Healthcare'
  | 'Retail'
  | 'Energy'
  | 'Finance'
  | 'Construction'
  | 'Agriculture'
  | 'Other';

export type ProjectStatus =
  | 'PreInvestment'
  | 'Planning'
  | 'InProgress'
  | 'OnHold'
  | 'Completed'
  | 'Failed';

export type RiskLevel = 'Low' | 'Medium' | 'High' | 'Critical';

export interface ProjectInput {
  id: string;
  name: string;
  industry: IndustryType;
  status: ProjectStatus;

  // Financials
  estimatedCost: number;       // ₹ lakhs
  availableBudget: number;
  expectedRevenue: number;
  breakEvenMonths: number;     // estimated

  // Time
  timelineDays: number;
  startDate: string;           // ISO date string

  // Team
  teamSize: number;
  seniorExperts: number;
  activeProjectsInOrg: number;
  totalOrgCapacity: number;    // max parallel projects

  // Vendor
  vendorCount: number;
  vendorReliabilityScore: number;  // 0–10
  hasSingleVendorDependency: boolean;

  // Market
  marketDemandScore: number;       // 0–10
  regulatoryRisk: number;          // 0–10
  competitionIntensity: number;    // 0–10

  // Risk factors (0–10 each)
  techComplexity: number;
  geopoliticalRisk: number;
  supplyChainRisk: number;

  // Live KPIs (Mode 2)
  percentComplete: number;
  actualCostToDate: number;
  daysElapsed: number;
  teamProductivity: number;       // 1.0 = 100%

  createdAt: string;
  notes: string;
}

export interface ProjectDNA {
  complexityIndex: number;            // 0–100
  financialAggressiveness: number;    // 0–100
  resourceIntensity: number;          // 0–100
  vendorDependencyRatio: number;      // 0–100
  riskFragilityIndex: number;         // 0–100
  organizationalStress: number;       // 0–100
}

export interface MonteCarloResult {
  simulations: number;
  p10CompletionDays: number;
  p50CompletionDays: number;
  p90CompletionDays: number;
  p10FinalCost: number;
  p50FinalCost: number;
  p90FinalCost: number;
  p10ROI: number;
  p50ROI: number;
  p90ROI: number;
  costDistribution: number[];
  timeDistribution: number[];
}

export interface RiskItem {
  category: string;
  name: string;
  probability: number;   // 0–1
  impact: number;        // 0–1
  level: RiskLevel;
  mitigation: string;
}

export interface HistoricalPattern {
  similarProjectsFound: number;
  avgDelayRate: number;
  avgCostOverrunRate: number;
  avgSuccessRate: number;
  matchDescription: string;
}

export interface DependencyNode {
  name: string;
  type: 'Task' | 'Vendor' | 'Resource' | 'External';
  dependents: number;
  isCritical: boolean;
  fragilityScore: number;
}

export interface StressScenario {
  name: string;
  description: string;
  newViabilityScore: number;
  newSuccessProbability: number;
  impactDelta: number;   // change from base
  resultRisk: RiskLevel;
}

export interface AnalysisResult {
  projectId: string;
  generatedAt: string;

  // Core scores
  viabilityScore: number;        // 0–100
  successProbability: number;    // 0–100
  failureProbability: number;
  estimatedCostOverrunPercent: number;
  estimatedDelayPercent: number;

  // Financial
  breakEvenMonth: number;
  npvLow: number;
  npvMid: number;
  npvHigh: number;

  // DNA
  dna: ProjectDNA;

  // Monte Carlo
  monteCarlo: MonteCarloResult;

  // Heatmap risks
  riskItems: RiskItem[];

  // Historical pattern
  pattern: HistoricalPattern;

  // Dependency graph
  dependencyGraph: DependencyNode[];

  // Stress test
  stressScenarios: StressScenario[];

  // Recommendations
  recommendations: string[];
  overallRisk: RiskLevel;
  verdict: string;
}
