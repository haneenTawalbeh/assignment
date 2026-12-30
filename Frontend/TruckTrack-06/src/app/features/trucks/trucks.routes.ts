import { Routes } from '@angular/router';

export const TrucksRoutes: Routes = [
    { path: '', loadComponent: () => import('./pages/trucks-list/trucks-list').then((m) => m.TrucksList) },
];
