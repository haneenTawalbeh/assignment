import { Routes } from '@angular/router';

export const TrackingRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'public',
  },
  {
    path: 'public',
    loadComponent: () =>
      import('./pages/public-tracking/public-tracking').then((m) => m.PublicTracking),
  },
  {
    path: 'live',
    loadComponent: () =>
      import('./pages/live-map/live-map').then((m) => m.LiveMap),
  },
];

export const trackingRoutes = TrackingRoutes;