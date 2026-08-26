'use client';

import { useState, useEffect, use } from 'react';
import Link from 'next/link';
import { getProjectById, getAnalysisResultForProject } from '@/lib/storage';
import { ProjectInput, AnalysisResult } from '@/lib/types';
import { DNARadarChart } from '@/components/charts/dna-radar-chart';
import { MonteCarloChart } from '@/components/charts/monte-carlo-chart';
import { RiskHeatmapGrid } from '@/components/charts/risk-heatmap-grid';
import { NPVChart } from '@/components/charts/npv-chart';
import {
  ArrowLeft,
  Zap,
  BarChart3,
  Dna,
  ShieldAlert,
  AlertTriangle,
  CheckCircle2,
  TrendingUp,
  FileText,
  Percent,
  Clock,
  DollarSign
} from 'lucide-react';

export default function ProjectDetailPage({ params }: { params: Promise<{ id: string }> }) {
  const resolvedParams = use(params);
  const [project, setProject] = useState<ProjectInput | null>(null);
  const [result, setResult] = useState<AnalysisResult | null>(null);

  useEffect(() => {
    const p = getProjectById(resolvedParams.id);
    if (p) {
      setProject(p);
      setResult(getAnalysisResultForProject(p));
    }
  }, [resolvedParams.id]);

  if (!project || !result) {
    return (
      <div className="text-center py-16 space-y-4">
        <p className="text-slate-400">Project record not found.</p>
        <Link href="/projects" className="text-cyan-400 text-xs font-semibold underline">
          Back to Project Portfolio
        </Link>
      </div>
    );
  }

  const getScoreBadge = (score: number) => {
    if (score >= 75) return 'text-emerald-400 border-emerald-500/30 bg-emerald-500/10';
    if (score >= 60) return 'text-cyan-400 border-cyan-500/30 bg-cyan-500/10';
    if (score >= 45) return 'text-amber-400 border-amber-500/30 bg-amber-500/10';
    return 'text-rose-400 border-rose-500/30 bg-rose-500/10';
  };

  return (
    <div className="space-y-8">
      {/* Top Header */}
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-slate-800 pb-6">
        <div>
          <div className="flex items-center space-x-2 text-xs text-slate-400 mb-1">
            <Link href="/projects" className="hover:text-slate-200">Projects</Link>
            <span>/</span>
            <span className="text-slate-300 font-semibold">{project.name}</span>
          </div>

          <h1 className="text-2xl md:text-3xl font-extrabold text-slate-100 flex items-center space-x-3">
            <span>{project.name}</span>
            <span className="text-xs bg-slate-800 text-slate-300 px-2.5 py-1 rounded-full font-mono font-medium">
              {project.industry}
            </span>
          </h1>
          <p className="text-xs text-slate-400 mt-1">{project.notes || 'Full AI Viability & Risk Intelligence Report'}</p>
        </div>

        {/* Quick Sub-Navigation Action Pills */}
        <div className="flex flex-wrap gap-2">
          <Link
            href={`/projects/${project.id}/stress-test`}
            className="inline-flex items-center space-x-1.5 bg-amber-500/10 hover:bg-amber-500/20 text-amber-400 border border-amber-500/30 text-xs font-semibold px-3 py-2 rounded-xl transition-all"
          >
            <Zap className="h-3.5 w-3.5" />
            <span>Stress Test</span>
          </Link>

          <Link
            href={`/projects/${project.id}/monte-carlo`}
            className="inline-flex items-center space-x-1.5 bg-sky-500/10 hover:bg-sky-500/20 text-sky-400 border border-sky-500/30 text-xs font-semibold px-3 py-2 rounded-xl transition-all"
          >
            <BarChart3 className="h-3.5 w-3.5" />
            <span>Monte Carlo</span>
          </Link>

          <Link
            href={`/projects/${project.id}/dna`}
            className="inline-flex items-center space-x-1.5 bg-purple-500/10 hover:bg-purple-500/20 text-purple-400 border border-purple-500/30 text-xs font-semibold px-3 py-2 rounded-xl transition-all"
          >
            <Dna className="h-3.5 w-3.5" />
            <span>DNA Radar</span>
          </Link>

          <Link
            href={`/projects/${project.id}/live`}
            className="inline-flex items-center space-x-1.5 bg-emerald-500/10 hover:bg-emerald-500/20 text-emerald-400 border border-emerald-500/30 text-xs font-semibold px-3 py-2 rounded-xl transition-all"
          >
            <ShieldAlert className="h-3.5 w-3.5" />
            <span>Live Risk Engine</span>
          </Link>
        </div>
      </div>

      {/* Main Score & Verdict Dashboard Banner */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        {/* Viability Gauge Box */}
        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-6 flex flex-col justify-between shadow-xl">
          <div>
            <span className="text-xs text-slate-400 uppercase tracking-widest font-semibold">Viability Score</span>
            <div className="flex items-baseline space-x-2 mt-2">
              <span className={`text-5xl font-extrabold font-mono ${getScoreBadge(result.viabilityScore).split(' ')[0]}`}>
                {result.viabilityScore.toFixed(0)}
              </span>
              <span className="text-slate-400 text-sm font-semibold">/ 100</span>
            </div>
          </div>

          <div className="mt-4 pt-4 border-t border-slate-800/80">
            <div className="flex justify-between text-xs mb-1">
              <span className="text-slate-400">Success Probability</span>
              <span className="font-mono text-emerald-400 font-bold">{result.successProbability.toFixed(0)}%</span>
            </div>
            <div className="w-full bg-slate-950 rounded-full h-2 overflow-hidden border border-slate-800">
              <div
                className="bg-emerald-500 h-full rounded-full transition-all duration-500"
                style={{ width: `${result.successProbability}%` }}
              />
            </div>
          </div>
        </div>

        {/* Board Verdict Banner */}
        <div className="md:col-span-2 bg-slate-900/90 border border-slate-800 rounded-2xl p-6 flex flex-col justify-between shadow-xl">
          <div>
            <div className="flex items-center justify-between mb-2">
              <span className="text-xs text-slate-400 uppercase tracking-widest font-semibold">Board-Level Verdict</span>
              <span className={`px-3 py-1 rounded-full border text-xs font-bold font-mono ${getScoreBadge(result.viabilityScore)}`}>
                Overall Risk: {result.overallRisk}
              </span>
            </div>

            <h2 className="text-xl font-bold text-slate-100 mt-1">
              {result.verdict}
            </h2>

            <p className="text-xs text-slate-300 mt-2 leading-relaxed">
              {result.pattern.matchDescription}
            </p>
          </div>

          <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 mt-4 pt-4 border-t border-slate-800/80 text-xs">
            <div>
              <div className="text-slate-400">Est. Cost Overrun</div>
              <div className="font-mono font-bold text-rose-400">+{result.estimatedCostOverrunPercent.toFixed(0)}%</div>
            </div>
            <div>
              <div className="text-slate-400">Est. Schedule Delay</div>
              <div className="font-mono font-bold text-amber-400">+{result.estimatedDelayPercent.toFixed(0)}%</div>
            </div>
            <div>
              <div className="text-slate-400">Break-Even</div>
              <div className="font-mono font-bold text-cyan-400">{result.breakEvenMonth.toFixed(0)} Months</div>
            </div>
            <div>
              <div className="text-slate-400">Monte Carlo P50 Cost</div>
              <div className="font-mono font-bold text-sky-400">₹{Math.round(result.monteCarlo.p50FinalCost)}L</div>
            </div>
          </div>
        </div>
      </div>

      {/* Visual Analytics Row: DNA Radar & Financial NPV */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* DNA Fingerprint Radar */}
        <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-3">
          <div className="flex items-center justify-between">
            <h3 className="text-sm font-bold text-slate-200 flex items-center space-x-2">
              <Dna className="h-4 w-4 text-purple-400" />
              <span>Project DNA Fingerprint</span>
            </h3>
            <Link href={`/projects/${project.id}/dna`} className="text-xs text-cyan-400 hover:underline">
              Inspect DNA Benchmarks →
            </Link>
          </div>
          <DNARadarChart dna={result.dna} />
        </div>

        {/* Financial NPV & Cashflow Forecast */}
        <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-3">
          <div className="flex items-center justify-between">
            <h3 className="text-sm font-bold text-slate-200 flex items-center space-x-2">
              <TrendingUp className="h-4 w-4 text-emerald-400" />
              <span>Net Present Value (NPV @ 12% Discount)</span>
            </h3>
          </div>
          <NPVChart npvLow={result.npvLow} npvMid={result.npvMid} npvHigh={result.npvHigh} />
        </div>
      </div>

      {/* Risk Items Heatmap Matrix & Table */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-4">
        <h3 className="text-sm font-bold text-slate-200 flex items-center space-x-2">
          <AlertTriangle className="h-4 w-4 text-amber-400" />
          <span>Risk Factor Heatmap & Mitigations</span>
        </h3>
        <RiskHeatmapGrid riskItems={result.riskItems} />
      </div>

      {/* AI Recommendation List */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-4">
        <h3 className="text-sm font-bold text-slate-200 flex items-center space-x-2">
          <CheckCircle2 className="h-4 w-4 text-cyan-400" />
          <span>AI Actionable Recommendations</span>
        </h3>

        <div className="space-y-2">
          {result.recommendations.map((rec, idx) => (
            <div key={idx} className="bg-slate-950/60 border border-slate-800 p-3 rounded-xl text-xs text-slate-200 leading-relaxed flex items-start space-x-3">
              <span className="font-mono text-cyan-400 font-bold shrink-0">{idx + 1}.</span>
              <span>{rec}</span>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
