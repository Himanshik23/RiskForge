'use client';

import {
  Radar,
  RadarChart,
  PolarGrid,
  PolarAngleAxis,
  PolarRadiusAxis,
  ResponsiveContainer,
  Tooltip
} from 'recharts';
import { ProjectDNA } from '@/lib/types';

interface DNARadarChartProps {
  dna: ProjectDNA;
}

export function DNARadarChart({ dna }: DNARadarChartProps) {
  const data = [
    { subject: 'Tech Complexity', value: Math.round(dna.complexityIndex), fullMark: 100 },
    { subject: 'Financial Aggressiveness', value: Math.round(dna.financialAggressiveness), fullMark: 100 },
    { subject: 'Resource Intensity', value: Math.round(dna.resourceIntensity), fullMark: 100 },
    { subject: 'Vendor Dependency', value: Math.round(dna.vendorDependencyRatio), fullMark: 100 },
    { subject: 'Risk Fragility', value: Math.round(dna.riskFragilityIndex), fullMark: 100 },
    { subject: 'Org Stress', value: Math.round(dna.organizationalStress), fullMark: 100 }
  ];

  return (
    <div className="w-full h-72 flex flex-col justify-center items-center">
      <ResponsiveContainer width="100%" height="100%">
        <RadarChart cx="50%" cy="50%" outerRadius="75%" data={data}>
          <PolarGrid stroke="#334155" strokeDasharray="3 3" />
          <PolarAngleAxis
            dataKey="subject"
            tick={{ fill: '#94a3b8', fontSize: 11, fontWeight: 500 }}
          />
          <PolarRadiusAxis
            angle={30}
            domain={[0, 100]}
            tick={{ fill: '#64748b', fontSize: 10 }}
          />
          <Radar
            name="Project DNA"
            dataKey="value"
            stroke="#06b6d4"
            fill="#06b6d4"
            fillOpacity={0.4}
          />
          <Tooltip
            contentStyle={{
              backgroundColor: '#0f172a',
              borderColor: '#334155',
              borderRadius: '0.5rem',
              color: '#f8fafc',
              fontSize: '12px'
            }}
          />
        </RadarChart>
      </ResponsiveContainer>
    </div>
  );
}
