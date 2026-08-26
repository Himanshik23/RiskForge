'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { saveStoredProject } from '@/lib/storage';
import { ProjectInput, IndustryType, ProjectStatus } from '@/lib/types';
import { PlusCircle, Sparkles, AlertCircle, ArrowLeft } from 'lucide-react';
import Link from 'next/link';

export default function NewProjectPage() {
  const router = useRouter();

  const [name, setName] = useState('');
  const [industry, setIndustry] = useState<IndustryType>('Software');
  const [status, setStatus] = useState<ProjectStatus>('PreInvestment');

  // Financials
  const [estimatedCost, setEstimatedCost] = useState<number>(500);
  const [availableBudget, setAvailableBudget] = useState<number>(550);
  const [expectedRevenue, setExpectedRevenue] = useState<number>(1000);
  const [breakEvenMonths, setBreakEvenMonths] = useState<number>(24);

  // Timeline & Team
  const [timelineDays, setTimelineDays] = useState<number>(365);
  const [teamSize, setTeamSize] = useState<number>(10);
  const [seniorExperts, setSeniorExperts] = useState<number>(3);
  const [activeProjectsInOrg, setActiveProjectsInOrg] = useState<number>(3);
  const [totalOrgCapacity, setTotalOrgCapacity] = useState<number>(6);

  // Vendor & Market
  const [vendorCount, setVendorCount] = useState<number>(2);
  const [vendorReliabilityScore, setVendorReliabilityScore] = useState<number>(7.5);
  const [hasSingleVendorDependency, setHasSingleVendorDependency] = useState<boolean>(false);

  // Scores (0-10)
  const [marketDemandScore, setMarketDemandScore] = useState<number>(7.0);
  const [regulatoryRisk, setRegulatoryRisk] = useState<number>(3.0);
  const [competitionIntensity, setCompetitionIntensity] = useState<number>(5.0);
  const [techComplexity, setTechComplexity] = useState<number>(6.0);
  const [geopoliticalRisk, setGeopoliticalRisk] = useState<number>(2.0);
  const [supplyChainRisk, setSupplyChainRisk] = useState<number>(3.0);

  // Live KPIs (Mode 2)
  const [percentComplete, setPercentComplete] = useState<number>(0);
  const [actualCostToDate, setActualCostToDate] = useState<number>(0);
  const [daysElapsed, setDaysElapsed] = useState<number>(0);

  const [notes, setNotes] = useState('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!name.trim()) return alert('Please enter project name.');

    const newProject: ProjectInput = {
      id: `proj-${Date.now()}`,
      name,
      industry,
      status,
      estimatedCost,
      availableBudget,
      expectedRevenue,
      breakEvenMonths,
      timelineDays,
      startDate: new Date().toISOString().split('T')[0],
      teamSize,
      seniorExperts,
      activeProjectsInOrg,
      totalOrgCapacity,
      vendorCount,
      vendorReliabilityScore,
      hasSingleVendorDependency,
      marketDemandScore,
      regulatoryRisk,
      competitionIntensity,
      techComplexity,
      geopoliticalRisk,
      supplyChainRisk,
      percentComplete,
      actualCostToDate,
      daysElapsed,
      teamProductivity: 1.0,
      createdAt: new Date().toISOString(),
      notes
    };

    saveStoredProject(newProject);
    router.push(`/projects/${newProject.id}`);
  };

  const industries: IndustryType[] = [
    'Manufacturing', 'Infrastructure', 'Software', 'Healthcare',
    'Retail', 'Energy', 'Finance', 'Construction', 'Agriculture', 'Other'
  ];

  return (
    <div className="max-w-4xl mx-auto space-y-6">
      <div className="flex items-center space-x-3">
        <Link href="/projects" className="text-slate-400 hover:text-slate-200">
          <ArrowLeft className="h-5 w-5" />
        </Link>
        <div>
          <h1 className="text-2xl font-extrabold text-slate-100 flex items-center space-x-2">
            <Sparkles className="h-6 w-6 text-cyan-400" />
            <span>New Risk & Viability Analysis</span>
          </h1>
          <p className="text-xs text-slate-400">
            Enter project parameters for Mode 1 (Pre-Investment) or Mode 2 (Live Monitoring).
          </p>
        </div>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6 bg-slate-900/80 border border-slate-800 rounded-2xl p-6 md:p-8 backdrop-blur-md">
        {/* Section 1: Basic Information */}
        <div className="space-y-4">
          <h2 className="text-sm font-bold text-cyan-400 uppercase tracking-wider border-b border-slate-800 pb-2">
            1. Project Profile & Mode Selection
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4 text-xs">
            <div className="space-y-1 md:col-span-2">
              <label className="text-slate-300 font-medium">Project Name *</label>
              <input
                type="text"
                required
                placeholder="e.g. NextGen Autonomous Warehouse"
                value={name}
                onChange={(e) => setName(e.target.value)}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 focus:outline-none focus:border-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <label className="text-slate-300 font-medium">Industry</label>
              <select
                value={industry}
                onChange={(e) => setIndustry(e.target.value as IndustryType)}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 focus:outline-none focus:border-cyan-500"
              >
                {industries.map((ind) => (
                  <option key={ind} value={ind}>{ind}</option>
                ))}
              </select>
            </div>

            <div className="space-y-1">
              <label className="text-slate-300 font-medium">Project Mode / Status</label>
              <select
                value={status}
                onChange={(e) => setStatus(e.target.value as ProjectStatus)}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 focus:outline-none focus:border-cyan-500 font-medium"
              >
                <option value="PreInvestment">Mode 1: Pre-Investment Feasibility</option>
                <option value="InProgress">Mode 2: Live Project Risk Engine</option>
                <option value="Planning">Planning Phase</option>
                <option value="OnHold">On Hold</option>
              </select>
            </div>

            <div className="space-y-1 md:col-span-2">
              <label className="text-slate-300 font-medium">Description / Context Notes</label>
              <input
                type="text"
                placeholder="Key scope, objectives, or strategic context..."
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 focus:outline-none focus:border-cyan-500"
              />
            </div>
          </div>
        </div>

        {/* Section 2: Financials & Timeline */}
        <div className="space-y-4">
          <h2 className="text-sm font-bold text-cyan-400 uppercase tracking-wider border-b border-slate-800 pb-2">
            2. Financial & Schedule Parameters
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-4 gap-4 text-xs">
            <div className="space-y-1">
              <label className="text-slate-300 font-medium">Estimated Cost (₹ Lakhs)</label>
              <input
                type="number"
                min={1}
                value={estimatedCost}
                onChange={(e) => setEstimatedCost(Number(e.target.value))}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 font-mono focus:border-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <label className="text-slate-300 font-medium">Available Budget (₹ Lakhs)</label>
              <input
                type="number"
                min={1}
                value={availableBudget}
                onChange={(e) => setAvailableBudget(Number(e.target.value))}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 font-mono focus:border-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <label className="text-slate-300 font-medium">Expected Revenue (₹ Lakhs)</label>
              <input
                type="number"
                min={0}
                value={expectedRevenue}
                onChange={(e) => setExpectedRevenue(Number(e.target.value))}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 font-mono focus:border-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <label className="text-slate-300 font-medium">Timeline (Days)</label>
              <input
                type="number"
                min={10}
                value={timelineDays}
                onChange={(e) => setTimelineDays(Number(e.target.value))}
                className="w-full bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-slate-200 font-mono focus:border-cyan-500"
              />
            </div>
          </div>
        </div>

        {/* Section 3: Risk Factors (0-10 Sliders) */}
        <div className="space-y-4">
          <h2 className="text-sm font-bold text-cyan-400 uppercase tracking-wider border-b border-slate-800 pb-2">
            3. Risk Vector Scoring (0–10 Rating Scale)
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-5 text-xs">
            <div className="space-y-1">
              <div className="flex justify-between text-slate-300 font-medium">
                <span>Tech Complexity</span>
                <span className="font-mono text-cyan-400">{techComplexity}/10</span>
              </div>
              <input
                type="range"
                min={0}
                max={10}
                step={0.5}
                value={techComplexity}
                onChange={(e) => setTechComplexity(Number(e.target.value))}
                className="w-full accent-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <div className="flex justify-between text-slate-300 font-medium">
                <span>Supply Chain Risk</span>
                <span className="font-mono text-cyan-400">{supplyChainRisk}/10</span>
              </div>
              <input
                type="range"
                min={0}
                max={10}
                step={0.5}
                value={supplyChainRisk}
                onChange={(e) => setSupplyChainRisk(Number(e.target.value))}
                className="w-full accent-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <div className="flex justify-between text-slate-300 font-medium">
                <span>Geopolitical Risk</span>
                <span className="font-mono text-cyan-400">{geopoliticalRisk}/10</span>
              </div>
              <input
                type="range"
                min={0}
                max={10}
                step={0.5}
                value={geopoliticalRisk}
                onChange={(e) => setGeopoliticalRisk(Number(e.target.value))}
                className="w-full accent-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <div className="flex justify-between text-slate-300 font-medium">
                <span>Market Demand Score</span>
                <span className="font-mono text-cyan-400">{marketDemandScore}/10</span>
              </div>
              <input
                type="range"
                min={0}
                max={10}
                step={0.5}
                value={marketDemandScore}
                onChange={(e) => setMarketDemandScore(Number(e.target.value))}
                className="w-full accent-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <div className="flex justify-between text-slate-300 font-medium">
                <span>Regulatory Risk</span>
                <span className="font-mono text-cyan-400">{regulatoryRisk}/10</span>
              </div>
              <input
                type="range"
                min={0}
                max={10}
                step={0.5}
                value={regulatoryRisk}
                onChange={(e) => setRegulatoryRisk(Number(e.target.value))}
                className="w-full accent-cyan-500"
              />
            </div>

            <div className="space-y-1">
              <div className="flex justify-between text-slate-300 font-medium">
                <span>Vendor Reliability Score</span>
                <span className="font-mono text-cyan-400">{vendorReliabilityScore}/10</span>
              </div>
              <input
                type="range"
                min={0}
                max={10}
                step={0.5}
                value={vendorReliabilityScore}
                onChange={(e) => setVendorReliabilityScore(Number(e.target.value))}
                className="w-full accent-cyan-500"
              />
            </div>
          </div>
        </div>

        {/* Single Vendor Dependency Checkbox */}
        <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 flex items-center justify-between text-xs">
          <div>
            <span className="font-semibold text-slate-200">Single Vendor Dependency?</span>
            <p className="text-slate-400">Check if project relies entirely on a single sole-source supplier or contractor.</p>
          </div>
          <input
            type="checkbox"
            checked={hasSingleVendorDependency}
            onChange={(e) => setHasSingleVendorDependency(e.target.checked)}
            className="h-5 w-5 accent-cyan-500 rounded"
          />
        </div>

        {/* Submit CTA */}
        <div className="pt-4 flex justify-end">
          <button
            type="submit"
            className="inline-flex items-center space-x-2 bg-gradient-to-r from-cyan-500 to-indigo-600 hover:from-cyan-400 hover:to-indigo-500 text-white font-bold text-sm px-6 py-3 rounded-xl shadow-lg transition-all"
          >
            <Sparkles className="h-4 w-4" />
            <span>Run AI Viability & Failure Analysis</span>
          </button>
        </div>
      </form>
    </div>
  );
}
