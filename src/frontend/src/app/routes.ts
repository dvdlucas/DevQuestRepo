import { Routes } from '@angular/router';
export const routes: Routes = [
  {
    path: 'trilha',
    loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.Dashboard),
  },
  {
    path: 'aula/:id',
    loadComponent: () => import('./features/lessons/lesson').then((m) => m.LessonPage),
  },
  {
    path: 'recompensas',
    loadComponent: () => import('./features/rewards/rewards').then((m) => m.Rewards),
  },
  {
    path: 'historico',
    loadComponent: () => import('./features/history/history').then((m) => m.HistoryPage),
  },
  {
    path: 'trilhas',
    loadComponent: () => import('./features/plan-drafts/plan-drafts').then((m) => m.PlanDrafts),
  },
  { path: '**', redirectTo: 'trilha' },
];
