'use client';

import { useState, useEffect, use } from 'react';
import Link from 'next/link';
import { getProjectById, getAnalysisResultForProject } from '@/lib/storage';
import { ProjectInput, AnalysisResult } from '@/lib/types';
import { DNARadarChart } from '@/components/charts/dna-radar-chart';
import { Dna, ArrowLeft, ShieldAlert } from 'lucide-react';

export default function DNAPage({ params }: { params: Promise<{ id: string }> }) {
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
    return <div className="text-slate-400 p-8">Loading DNA Radar...</div>;
  }

  const dna = result.dna;

  const dimensions = [
    { name: 'Complexity Index', value: dna.complexityIndex, desc: 'Technical & architectural challenge index (derived from tech complexity).' },
    { name: 'Financial Aggressiveness', value: dna.financialAggressiveness, desc: 'Cost-to-budget stretch ratio.' },
    { name: 'Resource Intensity', value: dna.resourceIntensity, desc: 'Inverse senior expert ratio on project team.' },
    { name: 'Vendor Dependency Ratio', value: dna.vendorDependencyRatio, desc: 'Single-vendor dependency exposure and reliability risk.' },
    { name: 'Risk Fragility Index', value: dna.riskFragilityIndex, desc: 'Combined fragility across tech, supply chain, and geopolitical vectors.' },
    { name: 'Organizational Stress', value: dna.organizationalStress, desc: 'Capacity load of active projects versus total organizational capacity.' }
  ];

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center space-x-3 border-b border-slate-800 pb-4">
        <Link href={`/projects/${project.id}`} className="text-slate-400 hover:text-slate-200">
          <ArrowLeft className="h-5 w-5" />
        </Link>
        <div>
          <h1 className="text-2xl font-extrabold text-slate-100 flex items-center space-x-2">
            <Dna className="h-6 w-6 text-purple-400" />
            <span>Project DNA Fingerprint Benchmarks</span>
          </h1>
          <p className="text-xs text-slate-400">
            Multi-dimensional radar analysis across 6 fundamental risk vectors for <span className="font-semibold text-slate-200">{project.name}</span>.
          </p>
        </div>
      </div>

      {/* Radar Chart & Explanation */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md flex flex-col justify-between">
          <h2 className="text-sm font-bold text-slate-200 uppercase tracking-wider mb-2">
            DNA Radar Visualization
          </h2>
          <DNARadarChart dna={dna} />
        </div>

        <div className="bg-slate-900/80 border border-slate-800 rounded-2xl p-6 shadow-md space-y-4">
          <h2 className="text-sm font-bold text-slate-200 uppercase tracking-wider">
            6-Dimension Fingerprint Breakdown
          </h2>

          <div className="space-y-3">
            {dimensions.map((dim, idx) => (
              <div key={idx} className="bg-slate-950 p-3 rounded-xl border border-slate-800 text-xs">
                <div className="flex justify-between items-center mb-1">
                  <span className="font-semibold text-slate-200">{dim.name}</span>
                  <span className="font-mono font-bold text-cyan-400">{Math.round(dim.value)} / 100</span>
                </div>
                <div className="w-full bg-slate-900 rounded-full h-1.5 overflow-hidden mb-1">
                  <div
                    className="bg-gradient-to-r from-cyan-500 to-indigo-500 h-full rounded-full"
                    style={{ width: `${Math.min(100, Math.max(0, dim.value))}%` }}
                  />
                </div>
                <p className="text-[11px] text-slate-400">{dim.desc}</p>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
