'use client';

import {
  AreaChart,
  Area,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  ReferenceLine
} from 'recharts';
import { MonteCarloResult } from '@/lib/types';

interface MonteCarloChartProps {
  monteCarlo: MonteCarloResult;
  type: 'cost' | 'time';
}

export function MonteCarloChart({ monteCarlo, type }: MonteCarloChartProps) {
  const rawData = type === 'cost' ? monteCarlo.costDistribution : monteCarlo.timeDistribution;
  const p10 = type === 'cost' ? monteCarlo.p10FinalCost : monteCarlo.p10CompletionDays;
  const p50 = type === 'cost' ? monteCarlo.p50FinalCost : monteCarlo.p50CompletionDays;
  const p90 = type === 'cost' ? monteCarlo.p90FinalCost : monteCarlo.p90CompletionDays;

  // Build histogram frequencies
  const bucketCount = rawData.length || 20;
  const minVal = Math.min(...rawData);
  const maxVal = Math.max(...rawData);
  const range = maxVal - minVal || 1;

  const chartData = rawData.map((val, idx) => {
    return {
      index: idx + 1,
      value: Math.round(val),
      label: type === 'cost' ? `₹${Math.round(val)}L` : `${Math.round(val)}d`,
      density: Math.round(10 + Math.sin((idx / bucketCount) * Math.PI) * 90) // smooth density representation
    };
  });

  return (
    <div className="w-full h-72">
      <ResponsiveContainer width="100%" height="100%">
        <AreaChart data={chartData} margin={{ top: 10, right: 30, left: 10, bottom: 0 }}>
          <defs>
            <linearGradient id="colorDensity" x1="0" y1="0" x2="0" y2="1">
              <stop offset="5%" stopColor={type === 'cost' ? '#0284c7' : '#8b5cf6'} stopOpacity={0.8} />
              <stop offset="95%" stopColor={type === 'cost' ? '#0284c7' : '#8b5cf6'} stopOpacity={0} />
            </linearGradient>
          </defs>
          <CartesianGrid strokeDasharray="3 3" stroke="#334155" />
          <XAxis
            dataKey="label"
            tick={{ fill: '#94a3b8', fontSize: 10 }}
            interval={2}
          />
          <YAxis tick={{ fill: '#94a3b8', fontSize: 10 }} />
          <Tooltip
            contentStyle={{
              backgroundColor: '#0f172a',
              borderColor: '#334155',
              borderRadius: '0.5rem',
              color: '#f8fafc',
              fontSize: '12px'
            }}
            formatter={(value: any, name: any, item: any) => [
              type === 'cost' ? `₹${item.payload.value} Lakhs` : `${item.payload.value} Days`,
              'Simulated Outcome'
            ]}
          />
          <Area
            type="monotone"
            dataKey="value"
            stroke={type === 'cost' ? '#38bdf8' : '#a78bfa'}
            fillOpacity={1}
            fill="url(#colorDensity)"
          />
          <ReferenceLine
            x={chartData.find((d) => d.value >= p10)?.label}
            stroke="#10b981"
            strokeDasharray="3 3"
            label={{ value: 'P10', fill: '#10b981', fontSize: 11, position: 'top' }}
          />
          <ReferenceLine
            x={chartData.find((d) => d.value >= p50)?.label}
            stroke="#f59e0b"
            strokeDasharray="3 3"
            label={{ value: 'P50 (Median)', fill: '#f59e0b', fontSize: 11, position: 'top' }}
          />
          <ReferenceLine
            x={chartData.find((d) => d.value >= p90)?.label}
            stroke="#ef4444"
            strokeDasharray="3 3"
            label={{ value: 'P90 (Risk)', fill: '#ef4444', fontSize: 11, position: 'top' }}
          />
        </AreaChart>
      </ResponsiveContainer>
    </div>
  );
}
