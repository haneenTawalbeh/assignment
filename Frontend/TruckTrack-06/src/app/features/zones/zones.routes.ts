import { Routes } from '@angular/router';

export const ZonesRoutes: Routes = [
     { path: '', loadComponent: () => import('./pages/zones-list/zones-list').then((m) => m.ZonesList) },
];
