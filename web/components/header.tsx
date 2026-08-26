'use client';

import Link from 'next/link';
import { Plus, Search, ShieldCheck } from 'lucide-react';

export function Header() {
  return (
    <header className="h-16 bg-slate-950/80 backdrop-blur-md border-b border-slate-800/80 px-6 flex items-center justify-between sticky top-0 z-20">
      <div className="flex items-center space-x-4">
        <div className="flex items-center space-x-2 text-xs text-slate-400 font-medium">
          <span className="text-slate-400">RiskForge Intelligence</span>
          <span>/</span>
          <span className="text-slate-200 font-semibold">Executive Dashboard</span>
        </div>
      </div>

      <div className="flex items-center space-x-4">
        {/* Quick Badge */}
        <div className="hidden md:flex items-center space-x-2 bg-slate-900 border border-slate-800 rounded-full px-3 py-1 text-xs text-slate-300">
          <ShieldCheck className="h-3.5 w-3.5 text-cyan-400" />
          <span>Monte Carlo Engine Active</span>
          <span className="h-1.5 w-1.5 rounded-full bg-emerald-400"></span>
        </div>

        {/* New Project CTA */}
        <Link
          href="/projects/new"
          className="inline-flex items-center space-x-2 bg-gradient-to-r from-cyan-600 to-indigo-600 hover:from-cyan-500 hover:to-indigo-500 text-white font-medium text-xs px-3.5 py-2 rounded-lg shadow-md shadow-cyan-950/50 transition-all"
        >
          <Plus className="h-4 w-4" />
          <span>New Risk Analysis</span>
        </Link>
      </div>
    </header>
  );
}
