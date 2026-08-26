'use client';

import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  Cell
} from 'recharts';

interface NPVChartProps {
  npvLow: number;
  npvMid: number;
  npvHigh: number;
}

export function NPVChart({ npvLow, npvMid, npvHigh }: NPVChartProps) {
  const data = [
    { scenario: 'Pessimistic (Low)', npv: Math.round(npvLow), color: '#ef4444' },
    { scenario: 'Base Case (Mid)', npv: Math.round(npvMid), color: '#3b82f6' },
    { scenario: 'Optimistic (High)', npv: Math.round(npvHigh), color: '#10b981' }
  ];

  return (
    <div className="w-full h-64">
      <ResponsiveContainer width="100%" height="100%">
        <BarChart data={data} margin={{ top: 15, right: 30, left: 20, bottom: 5 }}>
          <CartesianGrid strokeDasharray="3 3" stroke="#334155" />
          <XAxis dataKey="scenario" tick={{ fill: '#94a3b8', fontSize: 11 }} />
          <YAxis tick={{ fill: '#94a3b8', fontSize: 11 }} />
          <Tooltip
            contentStyle={{
              backgroundColor: '#0f172a',
              borderColor: '#334155',
              borderRadius: '0.5rem',
              color: '#f8fafc',
              fontSize: '12px'
            }}
            formatter={(val: any) => [`₹${val} Lakhs`, 'Net Present Value (NPV @ 12%)']}
          />
          <Bar dataKey="npv" radius={[6, 6, 0, 0]}>
            {data.map((entry, index) => (
              <Cell key={`cell-${index}`} fill={entry.color} />
            ))}
          </Bar>
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
}
