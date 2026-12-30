import { Routes } from '@angular/router';

export const AuditLogRoutes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/audit-log/audit-log').then((m) => m.AuditLogComponent),
  },
];