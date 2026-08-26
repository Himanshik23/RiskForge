'use client';

import { RiskItem } from '@/lib/types';
import { AlertCircle, AlertTriangle, ShieldCheck, HelpCircle } from 'lucide-react';

interface RiskHeatmapGridProps {
  riskItems: RiskItem[];
}

export function RiskHeatmapGrid({ riskItems }: RiskHeatmapGridProps) {
  // Sort items into 3x3 matrix: Probability (Low, Med, High) x Impact (Low, Med, High)
  const getCellItems = (probRange: [number, number], impactRange: [number, number]) => {
    return riskItems.filter(
      (item) =>
        item.probability >= probRange[0] &&
        item.probability < probRange[1] &&
        item.impact >= impactRange[0] &&
        item.impact < impactRange[1]
    );
  };

  const getLevelBadge = (level: string) => {
    switch (level) {
      case 'Critical':
        return 'bg-rose-500/20 text-rose-400 border-rose-500/30';
      case 'High':
        return 'bg-amber-500/20 text-amber-400 border-amber-500/30';
      case 'Medium':
        return 'bg-sky-500/20 text-sky-400 border-sky-500/30';
      default:
        return 'bg-emerald-500/20 text-emerald-400 border-emerald-500/30';
    }
  };

  return (
    <div className="space-y-6">
      {/* Risk Items Table */}
      <div className="overflow-x-auto rounded-xl border border-slate-800 bg-slate-900/60">
        <table className="w-full text-left text-xs text-slate-300">
          <thead className="bg-slate-950/80 text-slate-400 uppercase tracking-wider text-[11px] font-semibold border-b border-slate-800">
            <tr>
              <th className="px-4 py-3">Category</th>
              <th className="px-4 py-3">Risk Factor</th>
              <th className="px-4 py-3">Probability</th>
              <th className="px-4 py-3">Impact</th>
              <th className="px-4 py-3">Risk Level</th>
              <th className="px-4 py-3">Recommended Mitigation</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-800/60">
            {riskItems.map((item, idx) => (
              <tr key={idx} className="hover:bg-slate-800/40 transition-colors">
                <td className="px-4 py-3 font-medium text-slate-400">{item.category}</td>
                <td className="px-4 py-3 font-semibold text-slate-200">{item.name}</td>
                <td className="px-4 py-3 font-mono text-cyan-400">
                  {(item.probability * 100).toFixed(0)}%
                </td>
                <td className="px-4 py-3 font-mono text-indigo-400">
                  {(item.impact * 100).toFixed(0)}%
                </td>
                <td className="px-4 py-3">
                  <span
                    className={`inline-flex items-center px-2 py-0.5 rounded text-[11px] font-semibold border ${getLevelBadge(
                      item.level
                    )}`}
                  >
                    {item.level}
                  </span>
                </td>
                <td className="px-4 py-3 text-slate-400 text-xs leading-tight">{item.mitigation}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
