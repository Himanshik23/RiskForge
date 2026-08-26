import { ProjectInput, AnalysisResult } from './types';
import { SAMPLE_PROJECTS } from './sample-data';
import { analyzeProject } from './ai-engine';

const PROJECTS_KEY = 'pvfpe_web_projects_v1';

export function getStoredProjects(): ProjectInput[] {
  if (typeof window === 'undefined') return SAMPLE_PROJECTS;
  try {
    const raw = localStorage.getItem(PROJECTS_KEY);
    if (!raw) {
      localStorage.setItem(PROJECTS_KEY, JSON.stringify(SAMPLE_PROJECTS));
      return SAMPLE_PROJECTS;
    }
    const parsed = JSON.parse(raw);
    return Array.isArray(parsed) && parsed.length > 0 ? parsed : SAMPLE_PROJECTS;
  } catch (e) {
    console.error('Failed to load projects from localStorage:', e);
    return SAMPLE_PROJECTS;
  }
}

export function saveStoredProject(project: ProjectInput): ProjectInput[] {
  if (typeof window === 'undefined') return SAMPLE_PROJECTS;
  const current = getStoredProjects();
  const index = current.findIndex((p) => p.id === project.id);
  let updated: ProjectInput[];
  if (index >= 0) {
    updated = [...current];
    updated[index] = project;
  } else {
    updated = [project, ...current];
  }
  try {
    localStorage.setItem(PROJECTS_KEY, JSON.stringify(updated));
  } catch (e) {
    console.error('Failed to save project:', e);
  }
  return updated;
}

export function deleteStoredProject(id: string): ProjectInput[] {
  if (typeof window === 'undefined') return SAMPLE_PROJECTS;
  const current = getStoredProjects();
  const updated = current.filter((p) => p.id !== id);
  try {
    localStorage.setItem(PROJECTS_KEY, JSON.stringify(updated));
  } catch (e) {
    console.error('Failed to delete project:', e);
  }
  return updated;
}

export function getProjectById(id: string): ProjectInput | undefined {
  const projects = getStoredProjects();
  return projects.find((p) => p.id === id);
}

export function getAnalysisResultForProject(project: ProjectInput): AnalysisResult {
  return analyzeProject(project);
}
