'use client';

import { useState, useEffect } from 'react';
import Link from 'next/link';
import { getStoredProjects } from '@/lib/storage';
import { analyzeProject } from '@/lib/ai-engine';
import { ProjectInput, AnalysisResult } from '@/lib/types';
import { ProjectCard } from '@/components/project-card';
import {
  TrendingUp,
  AlertTriangle,
  Activity,
  Plus,
  ArrowRight,
  PieChart,
  Target,
  BarChart,
  Flame,
  CheckCircle2,
  XCircle,
  HelpCircle
} from 'lucide-react';

export default function DashboardPage() {
  const [projects, setProjects] = useState<ProjectInput[]>([]);
  const [mounted, setMounted] = useState(false);

  useEffect(() => {
    setProjects(getStoredProjects());
    setMounted(true);
  }, []);

  if (!mounted) {
    return (
      <div className="flex items-center justify-center h-64 text-slate-400">
        <Activity className="h-6 w-6 animate-spin text-cyan-400 mr-2" />
        <span>Initializing RiskForge AI Engine...</span>
      </div>
    );
  }

  // Calculate high-level executive analytics
  const results = projects.map((p) => ({ project: p, result: analyzeProject(p) }));
  const avgViability =
    results.length > 0
      ? results.reduce((acc, r) => acc + r.result.viabilityScore, 0) / results.length
      : 0;
  const criticalCount = results.filter((r) => r.result.overallRisk === 'Critical').length;
  const highCount = results.filter((r) => r.result.overallRisk === 'High').length;
  const totalBudget = projects.reduce((acc, p) => acc + p.estimatedCost, 0);

  return (
    <div className="space-y-8">
      {/* Hero Header */}
      <div className="relative overflow-hidden rounded-2xl bg-gradient-to-r from-slate-900 via-slate-900 to-indigo-950 border border-slate-800 p-6 md:p-8 shadow-2xl">
        <div className="relative z-10 max-w-3xl space-y-3">
          <div className="inline-flex items-center space-x-2 bg-cyan-500/10 border border-cyan-500/30 text-cyan-400 px-3 py-1 rounded-full text-xs font-semibold">
            <span className="h-2 w-2 rounded-full bg-cyan-400 animate-ping shrink-0" />
            <span>AI Investment Intelligence & Failure Prediction Engine</span>
          </div>

          <h1 className="text-2xl md:text-4xl font-extrabold text-slate-100 tracking-tight leading-tight">
            Predict Project Viability <span className="bg-gradient-to-r from-cyan-400 via-sky-300 to-indigo-300 bg-clip-text text-transparent">Before You Spend</span>
          </h1>

          <p className="text-sm text-slate-300 leading-relaxed">
            P-VFPE analyzes multi-factor financial risks, runs 1,000-iteration Monte Carlo simulations, calculates project DNA fingerprints, and provides board-level investment verdicts.
          </p>

          <div className="pt-2 flex flex-wrap gap-4">
            <Link
              href="/projects/new"
              className="inline-flex items-center space-x-2 bg-gradient-to-r from-cyan-500 to-indigo-600 hover:from-cyan-400 hover:to-indigo-500 text-white font-medium text-xs md:text-sm px-5 py-2.5 rounded-xl shadow-lg shadow-cyan-950/50 transition-all"
            >
              <Plus className="h-4 w-4" />
              <span>Start New Analysis</span>
            </Link>

            <Link
              href="/projects"
              className="inline-flex items-center space-x-2 bg-slate-800/80 hover:bg-slate-800 text-slate-200 font-medium text-xs md:text-sm px-5 py-2.5 rounded-xl border border-slate-700 transition-all"
            >
              <span>Explore Portfolio</span>
              <ArrowRight className="h-4 w-4 text-slate-400" />
            </Link>
          </div>
        </div>
      </div>

      {/* KPI Cards Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-5">
        <div className="bg-slate-900/80 border border-slate-800 rounded-xl p-5 shadow-sm backdrop-blur-sm">
          <div className="flex items-center justify-between text-slate-400 text-xs mb-2 font-medium">
            <span>Portfolio Viability Avg</span>
            <Target className="h-4 w-4 text-cyan-400" />
          </div>
          <div className="text-3xl font-extrabold text-slate-100 font-mono">
            {avgViability.toFixed(1)} <span className="text-xs text-slate-400 font-normal">/ 100</span>
          </div>
          <p className="text-[11px] text-slate-400 mt-1">Multi-factor weighted risk benchmark</p>
        </div>

        <div className="bg-slate-900/80 border border-slate-800 rounded-xl p-5 shadow-sm backdrop-blur-sm">
          <div className="flex items-center justify-between text-slate-400 text-xs mb-2 font-medium">
            <span>Active Projects</span>
            <Activity className="h-4 w-4 text-sky-400" />
          </div>
          <div className="text-3xl font-extrabold text-slate-100 font-mono">
            {projects.length}
          </div>
          <p className="text-[11px] text-slate-400 mt-1">Pre-investment & Live monitoring</p>
        </div>

        <div className="bg-slate-900/80 border border-slate-800 rounded-xl p-5 shadow-sm backdrop-blur-sm">
          <div className="flex items-center justify-between text-slate-400 text-xs mb-2 font-medium">
            <span>High/Critical Risk</span>
            <AlertTriangle className="h-4 w-4 text-rose-400" />
          </div>
          <div className="text-3xl font-extrabold text-rose-400 font-mono">
            {criticalCount + highCount}
          </div>
          <p className="text-[11px] text-slate-400 mt-1">Require immediate mitigation</p>
        </div>

        <div className="bg-slate-900/80 border border-slate-800 rounded-xl p-5 shadow-sm backdrop-blur-sm">
          <div className="flex items-center justify-between text-slate-400 text-xs mb-2 font-medium">
            <span>Total Capital Exposure</span>
            <TrendingUp className="h-4 w-4 text-emerald-400" />
          </div>
          <div className="text-3xl font-extrabold text-slate-100 font-mono">
            ₹{totalBudget.toLocaleString()}L
          </div>
          <p className="text-[11px] text-slate-400 mt-1">Total estimated investment value</p>
        </div>
      </div>

      {/* Projects Grid Section */}
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h2 className="text-lg font-bold text-slate-100">Evaluated Projects</h2>
            <p className="text-xs text-slate-400">Click any project to inspect stress test scenarios and Monte Carlo simulations.</p>
          </div>

          <Link
            href="/projects"
            className="text-xs font-semibold text-cyan-400 hover:text-cyan-300 flex items-center space-x-1"
          >
            <span>View All ({projects.length})</span>
            <ArrowRight className="h-3.5 w-3.5" />
          </Link>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {projects.map((p) => (
            <ProjectCard key={p.id} project={p} />
          ))}
        </div>
      </div>
    </div>
  );
}
