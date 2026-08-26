'use client';

import { useState, useEffect, use } from 'react';
import Link from 'next/link';
import { getProjectById, getAnalysisResultForProject } from '@/lib/storage';
import { ProjectInput, AnalysisResult } from '@/lib/types';
import { MonteCarloChart } from '@/components/charts/monte-carlo-chart';
import { BarChart3, ArrowLeft, RefreshCw, Layers } from 'lucide-react';

export default function MonteCarloPage({ params }: { params: Promise<{ id: string }> }) {
  const resolvedParams = use(params);
  const [project, setProject] = useState<ProjectInput | null>(null);
  const [result, setResult] = useState<AnalysisResult | null>(null);
  const [activeTab, setActiveTab] = useState<'cost' | 'time'>('cost');

  useEffect(() => {
    const p = getProjectById(resolvedParams.id);
    if (p) {
      setProject(p);
      setResult(getAnalysisResultForProject(p));
    }
  }, [resolvedParams.id]);

  if (!project || !result) {
    return <div className="text-slate-400 p-8">Running Monte Carlo simulations...</div>;
  }

  const mc = result.monteCarlo;

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between border-b border-slate-800 pb-4">
        <div className="flex items-center space-x-3">
          <Link href={`/projects/${project.id}`} className="text-slate-400 hover:text-slate-200">
            <ArrowLeft className="h-5 w-5" />
          </Link>
          <div>
            <h1 className="text-2xl font-extrabold text-slate-100 flex items-center space-x-2">
              <BarChart3 className="h-6 w-6 text-sky-400" />
              <span>Monte Carlo Risk Engine (1,000 Iterations)</span>
            </h1>
            <p className="text-xs text-slate-400">
              Triangular & Normal sampling of technical complexity, vendor reliability, and market demand for <span className="font-semibold text-slate-200">{project.name}</span>.
            </p>
          </div>
        </div>

        {/* View Toggle */}
        <div className="flex items-center bg-slate-900 border border-slate-800 rounded-xl p-1 text-xs">
          <button
            onClick={() => setActiveTab('cost')}
            className={`px-3 py-1.5 rounded-lg font-semibold transition-all ${
              activeTab === 'cost' ? 'bg-sky-500 text-white shadow-sm' : 'text-slate-400 hover:text-slate-200'
            }`}
          >
            Cost Distribution (₹ Lakhs)
          </button>
          <button
            onClick={() => setActiveTab('time')}
            className={`px-3 py-1.5 rounded-lg font-semibold transition-all ${
              activeTab === 'time' ? 'bg-purple-500 text-white shadow-sm' : 'text-slate-400 hover:text-slate-200'
            }`}
          >
            Completion Schedule (Days)
          </button>
        </div>
      </div>

      {/* Percentiles Summary Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-5 shadow-xl space-y-2">
          <div className="flex justify-between items-center text-xs">
            <span className="text-emerald-400 font-bold uppercase tracking-wider">P10 Scenario (Optimistic)</span>
            <span className="text-[10px] bg-emerald-500/20 text-emerald-400 px-2 py-0.5 rounded font-mono">10th Percentile</span>
          </div>
          <div className="text-3xl font-extrabold font-mono text-slate-100">
            {activeTab === 'cost' ? `₹${Math.round(mc.p10FinalCost)}L` : `${Math.round(mc.p10CompletionDays)} Days`}
          </div>
          <p className="text-[11px] text-slate-400">
            10% chance cost/time is lower than or equal to this benchmark.
          </p>
        </div>

        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-5 shadow-xl space-y-2">
          <div className="flex justify-between items-center text-xs">
            <span className="text-amber-400 font-bold uppercase tracking-wider">P50 Scenario (Median Base)</span>
            <span className="text-[10px] bg-amber-500/20 text-amber-400 px-2 py-0.5 rounded font-mono">50th Percentile</span>
          </div>
          <div className="text-3xl font-extrabold font-mono text-slate-100">
            {activeTab === 'cost' ? `₹${Math.round(mc.p50FinalCost)}L` : `${Math.round(mc.p50CompletionDays)} Days`}
          </div>
          <p className="text-[11px] text-slate-400">
            50% probability threshold (Most expected outcome).
          </p>
        </div>

        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-5 shadow-xl space-y-2">
          <div className="flex justify-between items-center text-xs">
            <span className="text-rose-400 font-bold uppercase tracking-wider">P90 Scenario (Risk Cap)</span>
            <span className="text-[10px] bg-rose-500/20 text-rose-400 px-2 py-0.5 rounded font-mono">90th Percentile</span>
          </div>
          <div className="text-3xl font-extrabold font-mono text-slate-100">
            {activeTab === 'cost' ? `₹${Math.round(mc.p90FinalCost)}L` : `${Math.round(mc.p90CompletionDays)} Days`}
          </div>
          <p className="text-[11px] text-slate-400">
            90% probability threshold (Conservative reserve planning).
          </p>
        </div>
      </div>

      {/* Main Histogram Visualizer */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-4">
        <h2 className="text-sm font-bold text-slate-200 uppercase tracking-wider">
          Simulated Frequency Distribution Density (1,000 Stochastic Runs)
        </h2>
        <MonteCarloChart monteCarlo={mc} type={activeTab} />
      </div>

      {/* Percentiles ROI Grid */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-4">
        <h2 className="text-sm font-bold text-slate-200 uppercase tracking-wider">
          Simulated Return on Investment (ROI %) Range
        </h2>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4 text-xs font-mono">
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800">
            <span className="text-slate-400 block text-[11px] mb-1">P10 ROI</span>
            <span className="text-xl font-bold text-emerald-400">+{mc.p10ROI.toFixed(1)}%</span>
          </div>
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800">
            <span className="text-slate-400 block text-[11px] mb-1">P50 ROI (Median)</span>
            <span className="text-xl font-bold text-sky-400">+{mc.p50ROI.toFixed(1)}%</span>
          </div>
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800">
            <span className="text-slate-400 block text-[11px] mb-1">P90 ROI (Conservative)</span>
            <span className="text-xl font-bold text-amber-400">+{mc.p90ROI.toFixed(1)}%</span>
          </div>
        </div>
      </div>
    </div>
  );
}
