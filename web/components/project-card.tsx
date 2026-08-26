'use client';

import Link from 'next/link';
import { ProjectInput, AnalysisResult } from '@/lib/types';
import { analyzeProject } from '@/lib/ai-engine';
import { Calendar, DollarSign, Clock, Users, ArrowUpRight, ShieldCheck, AlertTriangle } from 'lucide-react';

interface ProjectCardProps {
  project: ProjectInput;
  onDelete?: (id: string) => void;
}

export function ProjectCard({ project, onDelete }: ProjectCardProps) {
  const result: AnalysisResult = analyzeProject(project);

  const getViabilityBadge = (score: number) => {
    if (score >= 75) return 'bg-emerald-500/10 text-emerald-400 border-emerald-500/30';
    if (score >= 60) return 'bg-cyan-500/10 text-cyan-400 border-cyan-500/30';
    if (score >= 45) return 'bg-amber-500/10 text-amber-400 border-amber-500/30';
    return 'bg-rose-500/10 text-rose-400 border-rose-500/30';
  };

  return (
    <div className="bg-slate-900/80 border border-slate-800 hover:border-slate-700 rounded-xl p-5 shadow-lg backdrop-blur-sm transition-all duration-200 flex flex-col justify-between group">
      <div>
        {/* Top Header */}
        <div className="flex items-start justify-between mb-3">
          <div>
            <span className="inline-block text-[10px] font-semibold text-slate-400 uppercase tracking-widest bg-slate-800 px-2 py-0.5 rounded mb-1">
              {project.industry}
            </span>
            <h3 className="font-bold text-base text-slate-100 group-hover:text-cyan-400 transition-colors">
              {project.name}
            </h3>
          </div>

          <div
            className={`px-2.5 py-1 rounded-lg border text-xs font-mono font-bold ${getViabilityBadge(
              result.viabilityScore
            )}`}
          >
            {result.viabilityScore.toFixed(0)} / 100
          </div>
        </div>

        {/* Verdict Badge */}
        <div className="mb-4">
          <p className="text-xs text-slate-300 font-medium bg-slate-950/60 border border-slate-800 rounded-lg p-2 flex items-center space-x-2">
            <span className="h-2 w-2 rounded-full bg-cyan-400 shrink-0"></span>
            <span className="truncate">{result.verdict}</span>
          </p>
        </div>

        {/* Metrics Grid */}
        <div className="grid grid-cols-2 gap-3 text-xs mb-4">
          <div className="bg-slate-950/40 p-2.5 rounded-lg border border-slate-800/60">
            <div className="text-slate-400 text-[11px] mb-0.5">Budget vs Cost</div>
            <div className="font-semibold text-slate-200 font-mono">
              ₹{project.estimatedCost}L / ₹{project.availableBudget}L
            </div>
          </div>

          <div className="bg-slate-950/40 p-2.5 rounded-lg border border-slate-800/60">
            <div className="text-slate-400 text-[11px] mb-0.5">Success Prob.</div>
            <div className="font-semibold text-emerald-400 font-mono">
              {result.successProbability.toFixed(0)}%
            </div>
          </div>

          <div className="bg-slate-950/40 p-2.5 rounded-lg border border-slate-800/60">
            <div className="text-slate-400 text-[11px] mb-0.5">Est. Cost Overrun</div>
            <div className="font-semibold text-rose-400 font-mono">
              +{result.estimatedCostOverrunPercent.toFixed(0)}%
            </div>
          </div>

          <div className="bg-slate-950/40 p-2.5 rounded-lg border border-slate-800/60">
            <div className="text-slate-400 text-[11px] mb-0.5">Est. Timeline Delay</div>
            <div className="font-semibold text-amber-400 font-mono">
              +{result.estimatedDelayPercent.toFixed(0)}%
            </div>
          </div>
        </div>
      </div>

      {/* Action footer */}
      <div className="pt-3 border-t border-slate-800/60 flex items-center justify-between">
        <span className="text-[11px] text-slate-400 flex items-center space-x-1">
          <Clock className="h-3 w-3 text-slate-400" />
          <span>{project.timelineDays} Days Timeline</span>
        </span>

        <Link
          href={`/projects/${project.id}`}
          className="inline-flex items-center space-x-1 text-xs font-semibold text-cyan-400 hover:text-cyan-300 transition-colors"
        >
          <span>View Report</span>
          <ArrowUpRight className="h-3.5 w-3.5" />
        </Link>
      </div>
    </div>
  );
}
