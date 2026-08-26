'use client';

import { useState, useEffect, use } from 'react';
import Link from 'next/link';
import { getProjectById, getAnalysisResultForProject } from '@/lib/storage';
import { ProjectInput, AnalysisResult } from '@/lib/types';
import { Zap, ArrowLeft, RefreshCw, AlertTriangle, ShieldCheck } from 'lucide-react';

export default function StressTestPage({ params }: { params: Promise<{ id: string }> }) {
  const resolvedParams = use(params);
  const [project, setProject] = useState<ProjectInput | null>(null);
  const [baseResult, setBaseResult] = useState<AnalysisResult | null>(null);

  // Interactive slider offsets
  const [laborDrop, setLaborDrop] = useState<number>(0);         // -50% to +50%
  const [costSpike, setCostSpike] = useState<number>(0);         // 0% to 100%
  const [vendorDelay, setVendorDelay] = useState<number>(0);     // 0 to 120 days
  const [demandDrop, setDemandDrop] = useState<number>(0);       // 0% to 50%

  useEffect(() => {
    const p = getProjectById(resolvedParams.id);
    if (p) {
      setProject(p);
      setBaseResult(getAnalysisResultForProject(p));
    }
  }, [resolvedParams.id]);

  if (!project || !baseResult) {
    return <div className="text-slate-400 p-8">Loading stress testing engine...</div>;
  }

  // Calculate live dynamic stress impact
  let totalImpact = 0;
  totalImpact += (laborDrop / 10) * 3.5;
  totalImpact += (costSpike / 10) * 2.5;
  totalImpact += (vendorDelay / 15) * 1.5;
  totalImpact += (demandDrop / 10) * 2.0;

  if (project.hasSingleVendorDependency) totalImpact *= 1.25;
  if (project.techComplexity > 7) totalImpact *= 1.15;

  const currentViability = Math.max(0, Math.min(100, baseResult.viabilityScore - totalImpact));
  const currentSuccess = Math.max(0, Math.min(100, baseResult.successProbability - totalImpact * 0.8));

  const resetSliders = () => {
    setLaborDrop(0);
    setCostSpike(0);
    setVendorDelay(0);
    setDemandDrop(0);
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between border-b border-slate-800 pb-4">
        <div className="flex items-center space-x-3">
          <Link href={`/projects/${project.id}`} className="text-slate-400 hover:text-slate-200">
            <ArrowLeft className="h-5 w-5" />
          </Link>
          <div>
            <h1 className="text-2xl font-extrabold text-slate-100 flex items-center space-x-2">
              <Zap className="h-6 w-6 text-amber-400" />
              <span>Interactive What-If Stress Simulator</span>
            </h1>
            <p className="text-xs text-slate-400">
              Stress test <span className="font-semibold text-slate-200">{project.name}</span> under adverse operational & market shocks.
            </p>
          </div>
        </div>

        <button
          onClick={resetSliders}
          className="inline-flex items-center space-x-1 text-xs text-slate-400 hover:text-slate-200 bg-slate-900 border border-slate-800 px-3 py-1.5 rounded-lg"
        >
          <RefreshCw className="h-3.5 w-3.5" />
          <span>Reset Sliders</span>
        </button>
      </div>

      {/* Live Impact Scoreboard */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-6 shadow-xl space-y-2">
          <span className="text-xs text-slate-400 uppercase font-semibold">Base Viability Score</span>
          <div className="text-4xl font-extrabold font-mono text-cyan-400">
            {baseResult.viabilityScore.toFixed(0)} <span className="text-xs text-slate-500 font-normal">/ 100</span>
          </div>
          <p className="text-[11px] text-slate-400">Original un-stressed score</p>
        </div>

        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-6 shadow-xl space-y-2">
          <span className="text-xs text-slate-400 uppercase font-semibold">Stressed Viability Score</span>
          <div className="text-4xl font-extrabold font-mono text-amber-400">
            {currentViability.toFixed(0)} <span className="text-xs text-slate-500 font-normal">/ 100</span>
          </div>
          <div className="flex items-center space-x-1 text-xs font-semibold text-rose-400">
            <AlertTriangle className="h-3.5 w-3.5" />
            <span>Delta: -{totalImpact.toFixed(1)} points</span>
          </div>
        </div>

        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-6 shadow-xl space-y-2">
          <span className="text-xs text-slate-400 uppercase font-semibold">Stressed Success Prob.</span>
          <div className="text-4xl font-extrabold font-mono text-emerald-400">
            {currentSuccess.toFixed(0)}%
          </div>
          <p className="text-[11px] text-slate-400">Probability of achieving project goals</p>
        </div>
      </div>

      {/* Interactive Sliders Panel */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-6">
        <h2 className="text-sm font-bold text-slate-200 uppercase tracking-wider">
          Adjust Stress Parameters (Real-Time Re-calculation)
        </h2>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-6 text-xs">
          {/* Slider 1: Labor Productivity */}
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 space-y-2">
            <div className="flex justify-between font-semibold">
              <span className="text-slate-300">Labor Productivity Drop</span>
              <span className="font-mono text-amber-400">-{laborDrop}%</span>
            </div>
            <input
              type="range"
              min={0}
              max={50}
              step={5}
              value={laborDrop}
              onChange={(e) => setLaborDrop(Number(e.target.value))}
              className="w-full accent-amber-500"
            />
            <p className="text-[11px] text-slate-400">Simulates team attrition, key expert departures, or skill gaps.</p>
          </div>

          {/* Slider 2: Material / Vendor Cost */}
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 space-y-2">
            <div className="flex justify-between font-semibold">
              <span className="text-slate-300">Raw Material / Vendor Cost Inflation</span>
              <span className="font-mono text-amber-400">+{costSpike}%</span>
            </div>
            <input
              type="range"
              min={0}
              max={100}
              step={5}
              value={costSpike}
              onChange={(e) => setCostSpike(Number(e.target.value))}
              className="w-full accent-amber-500"
            />
            <p className="text-[11px] text-slate-400">Simulates supply chain price surges or unexpected component costs.</p>
          </div>

          {/* Slider 3: Vendor Delivery Slip */}
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 space-y-2">
            <div className="flex justify-between font-semibold">
              <span className="text-slate-300">Primary Vendor Schedule Slip</span>
              <span className="font-mono text-amber-400">+{vendorDelay} Days</span>
            </div>
            <input
              type="range"
              min={0}
              max={120}
              step={10}
              value={vendorDelay}
              onChange={(e) => setVendorDelay(Number(e.target.value))}
              className="w-full accent-amber-500"
            />
            <p className="text-[11px] text-slate-400">Simulates contractor delays or logistics hold-ups.</p>
          </div>

          {/* Slider 4: Market Demand Shock */}
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 space-y-2">
            <div className="flex justify-between font-semibold">
              <span className="text-slate-300">Market Demand Shortfall</span>
              <span className="font-mono text-amber-400">-{demandDrop}%</span>
            </div>
            <input
              type="range"
              min={0}
              max={50}
              step={5}
              value={demandDrop}
              onChange={(e) => setDemandDrop(Number(e.target.value))}
              className="w-full accent-amber-500"
            />
            <p className="text-[11px] text-slate-400">Simulates competitive price pressure or reduced post-launch uptake.</p>
          </div>
        </div>
      </div>

      {/* Pre-Defined Stress Scenarios Table */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-4">
        <h2 className="text-sm font-bold text-slate-200 uppercase tracking-wider">
          Standardized Industry Stress Scenarios
        </h2>

        <div className="overflow-x-auto rounded-xl border border-slate-800">
          <table className="w-full text-left text-xs text-slate-300">
            <thead className="bg-slate-950 text-slate-400 uppercase tracking-wider text-[11px] font-semibold border-b border-slate-800">
              <tr>
                <th className="px-4 py-3">Scenario Name</th>
                <th className="px-4 py-3">Stress Description</th>
                <th className="px-4 py-3">Stressed Viability</th>
                <th className="px-4 py-3">Stressed Success %</th>
                <th className="px-4 py-3">Result Risk</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800/60">
              {baseResult.stressScenarios.map((sc, idx) => (
                <tr key={idx} className="hover:bg-slate-800/40">
                  <td className="px-4 py-3 font-semibold text-slate-100">{sc.name}</td>
                  <td className="px-4 py-3 text-slate-400">{sc.description}</td>
                  <td className="px-4 py-3 font-mono font-bold text-amber-400">
                    {sc.newViabilityScore.toFixed(0)} / 100
                  </td>
                  <td className="px-4 py-3 font-mono text-emerald-400 font-bold">
                    {sc.newSuccessProbability.toFixed(0)}%
                  </td>
                  <td className="px-4 py-3 font-semibold">{sc.resultRisk}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
