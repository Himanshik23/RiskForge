'use client';

import { useState, useEffect } from 'react';
import Link from 'next/link';
import { getStoredProjects, deleteStoredProject } from '@/lib/storage';
import { ProjectInput, IndustryType, ProjectStatus } from '@/lib/types';
import { ProjectCard } from '@/components/project-card';
import { Plus, Search, Filter, Trash2, FolderKanban } from 'lucide-react';

export default function ProjectsPage() {
  const [projects, setProjects] = useState<ProjectInput[]>([]);
  const [search, setSearch] = useState('');
  const [selectedIndustry, setSelectedIndustry] = useState<string>('All');
  const [selectedStatus, setSelectedStatus] = useState<string>('All');

  useEffect(() => {
    setProjects(getStoredProjects());
  }, []);

  const handleDelete = (id: string) => {
    if (confirm('Are you sure you want to delete this project?')) {
      const updated = deleteStoredProject(id);
      setProjects(updated);
    }
  };

  const filtered = projects.filter((p) => {
    const matchesSearch = p.name.toLowerCase().includes(search.toLowerCase()) || p.notes.toLowerCase().includes(search.toLowerCase());
    const matchesInd = selectedIndustry === 'All' || p.industry === selectedIndustry;
    const matchesStatus = selectedStatus === 'All' || p.status === selectedStatus;
    return matchesSearch && matchesInd && matchesStatus;
  });

  const industries: IndustryType[] = [
    'Manufacturing', 'Infrastructure', 'Software', 'Healthcare',
    'Retail', 'Energy', 'Finance', 'Construction', 'Agriculture', 'Other'
  ];

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-extrabold text-slate-100 flex items-center space-x-2">
            <FolderKanban className="h-6 w-6 text-cyan-400" />
            <span>Project Management Portfolio</span>
          </h1>
          <p className="text-xs text-slate-400">
            View, filter, and manage all investment feasibility evaluations.
          </p>
        </div>

        <Link
          href="/projects/new"
          className="inline-flex items-center space-x-2 bg-gradient-to-r from-cyan-600 to-indigo-600 hover:from-cyan-500 hover:to-indigo-500 text-white font-medium text-xs px-4 py-2.5 rounded-xl shadow-md transition-all self-start"
        >
          <Plus className="h-4 w-4" />
          <span>New Risk Analysis</span>
        </Link>
      </div>

      {/* Filter Controls */}
      <div className="bg-slate-900/90 border border-slate-800 rounded-xl p-4 flex flex-col md:flex-row gap-4">
        <div className="relative flex-1">
          <Search className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
          <input
            type="text"
            placeholder="Search project by name or notes..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full bg-slate-950 border border-slate-800 rounded-lg pl-9 pr-4 py-2 text-xs text-slate-200 focus:outline-none focus:border-cyan-500 transition-colors"
          />
        </div>

        <div className="flex flex-wrap gap-3">
          <select
            value={selectedIndustry}
            onChange={(e) => setSelectedIndustry(e.target.value)}
            className="bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-xs text-slate-300 focus:outline-none focus:border-cyan-500"
          >
            <option value="All">All Industries</option>
            {industries.map((ind) => (
              <option key={ind} value={ind}>{ind}</option>
            ))}
          </select>

          <select
            value={selectedStatus}
            onChange={(e) => setSelectedStatus(e.target.value)}
            className="bg-slate-950 border border-slate-800 rounded-lg px-3 py-2 text-xs text-slate-300 focus:outline-none focus:border-cyan-500"
          >
            <option value="All">All Statuses</option>
            <option value="PreInvestment">Pre-Investment</option>
            <option value="InProgress">In Progress (Live)</option>
            <option value="Planning">Planning</option>
            <option value="OnHold">On Hold</option>
            <option value="Completed">Completed</option>
          </select>
        </div>
      </div>

      {/* Projects Grid */}
      {filtered.length === 0 ? (
        <div className="bg-slate-900/50 border border-slate-800 rounded-xl p-12 text-center space-y-3">
          <p className="text-slate-400 text-sm">No projects found matching your search parameters.</p>
          <Link
            href="/projects/new"
            className="inline-flex items-center space-x-2 text-xs text-cyan-400 hover:text-cyan-300 font-semibold"
          >
            <Plus className="h-4 w-4" />
            <span>Create your first project</span>
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {filtered.map((p) => (
            <div key={p.id} className="relative group">
              <ProjectCard project={p} />
              <button
                onClick={() => handleDelete(p.id)}
                title="Delete Project"
                className="absolute top-4 right-4 text-slate-400 hover:text-rose-400 opacity-0 group-hover:opacity-100 transition-opacity p-1 bg-slate-950/80 rounded-md border border-slate-800"
              >
                <Trash2 className="h-4 w-4" />
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
