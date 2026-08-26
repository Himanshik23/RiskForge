'use client';

import { useState, useEffect, use } from 'react';
import Link from 'next/link';
import { getProjectById, saveStoredProject, getAnalysisResultForProject } from '@/lib/storage';
import { ProjectInput, AnalysisResult } from '@/lib/types';
import { ShieldAlert, ArrowLeft, RefreshCw, AlertTriangle, CheckCircle2, TrendingUp, Flame } from 'lucide-react';

export default function LiveMonitorPage({ params }: { params: Promise<{ id: string }> }) {
  const resolvedParams = use(params);
  const [project, setProject] = useState<ProjectInput | null>(null);

  // Live KPI state
  const [percentComplete, setPercentComplete] = useState<number>(38);
  const [actualCostToDate, setActualCostToDate] = useState<number>(92);
  const [daysElapsed, setDaysElapsed] = useState<number>(104);

  useEffect(() => {
    const p = getProjectById(resolvedParams.id);
    if (p) {
      setProject(p);
      setPercentComplete(p.percentComplete || 38);
      setActualCostToDate(p.actualCostToDate || Math.round(p.estimatedCost * 0.4));
      setDaysElapsed(p.daysElapsed || Math.round(p.timelineDays * 0.35));
    }
  }, [resolvedParams.id]);

  if (!project) {
    return <div className="text-slate-400 p-8">Loading Live Risk Engine...</div>;
  }

  // Update project in state & local storage
  const handleUpdate = (pct: number, cost: number, days: number) => {
    setPercentComplete(pct);
    setActualCostToDate(cost);
    setDaysElapsed(days);

    const updated: ProjectInput = {
      ...project,
      status: 'InProgress',
      percentComplete: pct,
      actualCostToDate: cost,
      daysElapsed: days
    };
    saveStoredProject(updated);
  };

  // Live KPI Calculations
  const expectedCostSoFar = (project.estimatedCost * (percentComplete / 100)) || 1;
  const burnRate = actualCostToDate / expectedCostSoFar;
  const isOverBurning = burnRate > 1.15;

  const expectedDaysSoFar = (project.timelineDays * (percentComplete / 100)) || 1;
  const scheduleVelocity = daysElapsed / expectedDaysSoFar;
  const isBehindSchedule = scheduleVelocity > 1.15;

  const currentResult = getAnalysisResultForProject({
    ...project,
    status: 'InProgress',
    percentComplete,
    actualCostToDate,
    daysElapsed
  });

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center space-x-3 border-b border-slate-800 pb-4">
        <Link href={`/projects/${project.id}`} className="text-slate-400 hover:text-slate-200">
          <ArrowLeft className="h-5 w-5" />
        </Link>
        <div>
          <h1 className="text-2xl font-extrabold text-slate-100 flex items-center space-x-2">
            <ShieldAlert className="h-6 w-6 text-emerald-400" />
            <span>Mode 2: Live Project Risk & Burn Rate Engine</span>
          </h1>
          <p className="text-xs text-slate-400">
            Real-time execution tracking, cost burn-rate penalty analysis, and schedule slip indicators for <span className="font-semibold text-slate-200">{project.name}</span>.
          </p>
        </div>
      </div>

      {/* Burn Rate & Velocity Warning Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div className={`border rounded-2xl p-6 shadow-xl space-y-2 ${isOverBurning ? 'bg-rose-950/20 border-rose-800/80' : 'bg-slate-900/90 border-slate-800'}`}>
          <div className="flex justify-between items-center text-xs">
            <span className="text-slate-400 uppercase font-semibold">Cost Burn Rate Ratio</span>
            <Flame className={`h-4 w-4 ${isOverBurning ? 'text-rose-400 animate-pulse' : 'text-emerald-400'}`} />
          </div>
          <div className="text-4xl font-extrabold font-mono text-slate-100">
            {burnRate.toFixed(2)}x
          </div>
          <p className="text-[11px] text-slate-400">
            {isOverBurning ? '🔴 OVER-BURNING: Actual spend exceeds completed work value!' : '✅ Spend is aligned with progress.'}
          </p>
        </div>

        <div className={`border rounded-2xl p-6 shadow-xl space-y-2 ${isBehindSchedule ? 'bg-amber-950/20 border-amber-800/80' : 'bg-slate-900/90 border-slate-800'}`}>
          <div className="flex justify-between items-center text-xs">
            <span className="text-slate-400 uppercase font-semibold">Schedule Slippage Ratio</span>
            <TrendingUp className={`h-4 w-4 ${isBehindSchedule ? 'text-amber-400' : 'text-cyan-400'}`} />
          </div>
          <div className="text-4xl font-extrabold font-mono text-slate-100">
            {scheduleVelocity.toFixed(2)}x
          </div>
          <p className="text-[11px] text-slate-400">
            {isBehindSchedule ? '⚠ BEHIND SCHEDULE: Days elapsed exceeding completion rate.' : '✅ Timeline on track.'}
          </p>
        </div>

        <div className="bg-slate-900/90 border border-slate-800 rounded-2xl p-6 shadow-xl space-y-2">
          <span className="text-xs text-slate-400 uppercase font-semibold">Live Viability Rating</span>
          <div className="text-4xl font-extrabold font-mono text-cyan-400">
            {currentResult.viabilityScore.toFixed(0)} <span className="text-xs text-slate-500 font-normal">/ 100</span>
          </div>
          <p className="text-[11px] text-slate-400">Dynamically penalized by live burn rate</p>
        </div>
      </div>

      {/* Live Sliders Control Panel */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-6">
        <h2 className="text-sm font-bold text-slate-200 uppercase tracking-wider">
          Update Live Execution Progress & Financials
        </h2>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 text-xs">
          {/* Slider 1: % Complete */}
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 space-y-2">
            <div className="flex justify-between font-semibold">
              <span className="text-slate-300">Work Completed</span>
              <span className="font-mono text-emerald-400">{percentComplete}%</span>
            </div>
            <input
              type="range"
              min={1}
              max={100}
              value={percentComplete}
              onChange={(e) => handleUpdate(Number(e.target.value), actualCostToDate, daysElapsed)}
              className="w-full accent-emerald-500"
            />
          </div>

          {/* Slider 2: Actual Cost */}
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 space-y-2">
            <div className="flex justify-between font-semibold">
              <span className="text-slate-300">Actual Cost to Date</span>
              <span className="font-mono text-cyan-400">₹{actualCostToDate}L</span>
            </div>
            <input
              type="range"
              min={0}
              max={project.estimatedCost * 1.5}
              step={5}
              value={actualCostToDate}
              onChange={(e) => handleUpdate(percentComplete, Number(e.target.value), daysElapsed)}
              className="w-full accent-cyan-500"
            />
          </div>

          {/* Slider 3: Days Elapsed */}
          <div className="bg-slate-950 p-4 rounded-xl border border-slate-800 space-y-2">
            <div className="flex justify-between font-semibold">
              <span className="text-slate-300">Days Elapsed</span>
              <span className="font-mono text-sky-400">{daysElapsed} Days</span>
            </div>
            <input
              type="range"
              min={1}
              max={project.timelineDays * 1.5}
              step={5}
              value={daysElapsed}
              onChange={(e) => handleUpdate(percentComplete, actualCostToDate, Number(e.target.value))}
              className="w-full accent-sky-500"
            />
          </div>
        </div>
      </div>
    </div>
  );
}
