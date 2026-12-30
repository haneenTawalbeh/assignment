import { Routes } from '@angular/router';

export const TripsRoutes: Routes = [
    { path: '', loadComponent: () => import('./pages/trips-list/trips-list').then((m) => m.TripsList) },
];
