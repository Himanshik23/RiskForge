'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import {
  LayoutDashboard,
  FolderKanban,
  PlusCircle,
  Activity,
  Zap,
  BarChart3,
  Dna,
  ShieldAlert
} from 'lucide-react';

export function Sidebar() {
  const pathname = usePathname();

  const navItems = [
    { label: 'Executive Overview', href: '/', icon: LayoutDashboard },
    { label: 'All Projects', href: '/projects', icon: FolderKanban },
    { label: 'New Risk Analysis', href: '/projects/new', icon: PlusCircle },
  ];

  // Extract selected project id if on a project detail page
  const projectMatch = pathname.match(/\/projects\/([^\/]+)/);
  const selectedProjectId = projectMatch && projectMatch[1] !== 'new' ? projectMatch[1] : null;

  return (
    <aside className="w-64 bg-slate-950 border-r border-slate-800 text-slate-200 flex flex-col h-screen sticky top-0 z-30 shrink-0">
      {/* Brand Logo & Name */}
      <div className="p-5 border-b border-slate-800/80 flex items-center space-x-3">
        <div className="h-10 w-10 rounded-xl bg-gradient-to-tr from-cyan-600 to-indigo-600 flex items-center justify-center shadow-lg shadow-cyan-500/20 text-white font-bold text-lg">
          ⚡
        </div>
        <div>
          <h1 className="font-extrabold text-base tracking-wider bg-gradient-to-r from-cyan-400 via-sky-300 to-indigo-300 bg-clip-text text-transparent">
            RiskForge
          </h1>
          <p className="text-[10px] text-slate-400 font-mono uppercase tracking-widest">
            AI Risk & Viability Engine
          </p>
        </div>
      </div>

      {/* Main Navigation */}
      <div className="flex-1 overflow-y-auto px-3 py-4 space-y-6">
        <div>
          <p className="px-3 text-[11px] font-semibold text-slate-400 uppercase tracking-wider mb-2">
            Platform Core
          </p>
          <nav className="space-y-1">
            {navItems.map((item) => {
              const Icon = item.icon;
              const isActive = pathname === item.href;
              return (
                <Link
                  key={item.href}
                  href={item.href}
                  className={`flex items-center space-x-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-all duration-150 ${
                    isActive
                      ? 'bg-cyan-500/10 text-cyan-400 border-l-2 border-cyan-400 font-semibold shadow-sm'
                      : 'text-slate-400 hover:text-slate-200 hover:bg-slate-900/80'
                  }`}
                >
                  <Icon className={`h-4 w-4 ${isActive ? 'text-cyan-400' : 'text-slate-400'}`} />
                  <span>{item.label}</span>
                </Link>
              );
            })}
          </nav>
        </div>

        {/* Dynamic Project Analysis Tools Menu if a project is active */}
        {selectedProjectId && (
          <div>
            <p className="px-3 text-[11px] font-semibold text-cyan-400/80 uppercase tracking-wider mb-2 flex items-center justify-between">
              <span>Project Analytics</span>
              <span className="h-1.5 w-1.5 rounded-full bg-cyan-400 animate-pulse" />
            </p>
            <nav className="space-y-1">
              <Link
                href={`/projects/${selectedProjectId}`}
                className={`flex items-center space-x-3 px-3 py-2 rounded-lg text-xs font-medium transition-all ${
                  pathname === `/projects/${selectedProjectId}`
                    ? 'bg-indigo-500/10 text-indigo-400 border-l-2 border-indigo-400 font-semibold'
                    : 'text-slate-400 hover:text-slate-200 hover:bg-slate-900/60'
                }`}
              >
                <Activity className="h-3.5 w-3.5" />
                <span>Viability Report</span>
              </Link>

              <Link
                href={`/projects/${selectedProjectId}/stress-test`}
                className={`flex items-center space-x-3 px-3 py-2 rounded-lg text-xs font-medium transition-all ${
                  pathname.includes('/stress-test')
                    ? 'bg-amber-500/10 text-amber-400 border-l-2 border-amber-400 font-semibold'
                    : 'text-slate-400 hover:text-slate-200 hover:bg-slate-900/60'
                }`}
              >
                <Zap className="h-3.5 w-3.5 text-amber-400" />
                <span>Stress Testing</span>
              </Link>

              <Link
                href={`/projects/${selectedProjectId}/monte-carlo`}
                className={`flex items-center space-x-3 px-3 py-2 rounded-lg text-xs font-medium transition-all ${
                  pathname.includes('/monte-carlo')
                    ? 'bg-sky-500/10 text-sky-400 border-l-2 border-sky-400 font-semibold'
                    : 'text-slate-400 hover:text-slate-200 hover:bg-slate-900/60'
                }`}
              >
                <BarChart3 className="h-3.5 w-3.5 text-sky-400" />
                <span>Monte Carlo (1k)</span>
              </Link>

              <Link
                href={`/projects/${selectedProjectId}/dna`}
                className={`flex items-center space-x-3 px-3 py-2 rounded-lg text-xs font-medium transition-all ${
                  pathname.includes('/dna')
                    ? 'bg-purple-500/10 text-purple-400 border-l-2 border-purple-400 font-semibold'
                    : 'text-slate-400 hover:text-slate-200 hover:bg-slate-900/60'
                }`}
              >
                <Dna className="h-3.5 w-3.5 text-purple-400" />
                <span>DNA Fingerprint</span>
              </Link>

              <Link
                href={`/projects/${selectedProjectId}/live`}
                className={`flex items-center space-x-3 px-3 py-2 rounded-lg text-xs font-medium transition-all ${
                  pathname.includes('/live')
                    ? 'bg-emerald-500/10 text-emerald-400 border-l-2 border-emerald-400 font-semibold'
                    : 'text-slate-400 hover:text-slate-200 hover:bg-slate-900/60'
                }`}
              >
                <ShieldAlert className="h-3.5 w-3.5 text-emerald-400" />
                <span>Live KPI Risk Engine</span>
              </Link>
            </nav>
          </div>
        )}
      </div>

      {/* Footer Info */}
      <div className="p-4 border-t border-slate-900 bg-slate-950/80">
        <div className="bg-slate-900/90 rounded-lg p-3 border border-slate-800 text-xs">
          <div className="flex items-center justify-between text-slate-400 mb-1">
            <span className="font-semibold text-slate-300">P-VFPE v2.5</span>
            <span className="text-[10px] bg-emerald-500/20 text-emerald-400 px-1.5 py-0.5 rounded font-mono">
              Web SaaS
            </span>
          </div>
          <p className="text-[11px] text-slate-400 leading-tight">
            AI Investment Intelligence & Failure Predictor Engine
          </p>
        </div>
      </div>
    </aside>
  );
}
