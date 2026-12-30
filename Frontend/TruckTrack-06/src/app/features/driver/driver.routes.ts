import { Routes } from '@angular/router';

export const DriverRoutes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./pages/driver-dashboard/driver-dashboard').then((m) => m.DriverDashboard),
  },
  {
    path: 'trips',
    loadComponent: () =>
      import('./pages/my-trips/my-trips').then((m) => m.MyTrips),
  },
  {
    path: 'trips/:id',
    loadComponent: () =>
      import('./pages/trip-details/trip-details').then((m) => m.TripDetails),
  },
  {
    path: 'pod',
    loadComponent: () =>
      import('./pages/proof-of-delivery/proof-of-delivery').then((m) => m.ProofOfDelivery),
  },
  {
    path: 'profile',
    loadComponent: () =>
      import('../users/pages/profile/profile').then((m) => m.Profile),
  },
  {
    path: 'notifications',
    loadChildren: () =>
      import('../notifications/notifications.routes').then((m) => m.NotificationsRoutes),
  },
];