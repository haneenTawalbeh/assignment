import { Routes } from '@angular/router';
import { AdminLayout } from './layouts/admin-layout/admin-layout';
import { AuthLayout } from './layouts/auth-layout/auth-layout';
import { DispatcherLayout } from './layouts/dispatcher-layout/dispatcher-layout';
import { DriverLayout } from './layouts/driver-layout/driver-layout';
import { PublicLayout } from './layouts/public-layout/public-layout';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { Roles } from './core/models/role.model';

const profile = () =>
  import('./features/users/pages/profile/profile').then((m) => m.Profile);
const notFound = () =>
  import('./features/public/pages/not-found/not-found').then((m) => m.NotFound);

export const routes: Routes = [
  // Public
  {
    path: '',
    component: PublicLayout,
    children: [
      {
        path: '',
        loadChildren: () =>
          import('./features/public/public.routes').then((m) => m.PublicRoutes),
      },
      {
        path: 'public-tracking',
        loadComponent: () =>
          import('./features/tracking/pages/public-tracking/public-tracking').then(
            (m) => m.PublicTracking
          ),
      },
    ],
  },

  // Auth
  {
    path: 'auth',
    component: AuthLayout,
    loadChildren: () =>
      import('./features/auth/auth.routes').then((m) => m.AuthRoutes),
  },

  // Shared Notifications (Driver wrapped with DriverLayout)
  {
    path: 'notifications',
    component: DriverLayout,
    canActivate: [authGuard, roleGuard],
    data: { roles: [Roles.Driver] },
    loadChildren: () =>
      import('./features/notifications/notifications.routes').then(
        (m) => m.NotificationsRoutes
      ),
  },
  
// Admin
  {
    path: 'admin',
    component: AdminLayout,
    canActivate: [authGuard, roleGuard],
    data: { roles: [Roles.Admin] },
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        loadChildren: () =>
          import('./features/dashboard/dashboard.routes').then(
            (m) => m.DashboardRoutes
          ),
      },
      {
        path: 'users',
        loadChildren: () =>
          import('./features/users/users.routes').then((m) => m.UsersRoutes),
      },
      {
        path: 'audit-log',
        loadChildren: () =>
          import('./features/audit-log/audit-log.routes').then(
            (m) => m.AuditLogRoutes
          ),
      },
      {
        path: 'alerts',
        loadChildren: () =>
          import('./features/alerts/alerts.routes').then((m) => m.AlertsRoutes),
      },
      {
        path: 'notifications',
        loadChildren: () =>
          import('./features/notifications/notifications.routes').then(
            (m) => m.NotificationsRoutes
          ),
      },
      { path: 'profile', loadComponent: profile },
    ],
  },
  // Dispatcher
  {
    path: 'dispatcher',
    component: DispatcherLayout,
    canActivate: [authGuard, roleGuard],
    data: { roles: [Roles.Dispatcher] },
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        loadChildren: () =>
          import('./features/dashboard/dashboard.routes').then(
            (m) => m.DashboardRoutes
          ),
      },
      {
        path: 'live-map',
        loadComponent: () =>
          import('./features/tracking/pages/live-map/live-map').then(
            (m) => m.LiveMap
          ),
      },
      {
        path: 'trips',
        loadChildren: () =>
          import('./features/trips/trips.routes').then((m) => m.TripsRoutes),
      },
      {
        path: 'trucks',
        loadChildren: () =>
          import('./features/trucks/trucks.routes').then((m) => m.TrucksRoutes),
      },
      {
        path: 'customers',
        loadChildren: () =>
          import('./features/customers/customers.routes').then(
            (m) => m.CustomersRoutes
          ),
      },
      {
        path: 'zones',
        loadChildren: () =>
          import('./features/zones/zones.routes').then((m) => m.ZonesRoutes),
      },
      {
        path: 'alerts',
        loadChildren: () =>
          import('./features/alerts/alerts.routes').then((m) => m.AlertsRoutes),
      },
      {
        path: 'notifications',
        loadChildren: () =>
          import('./features/notifications/notifications.routes').then(
            (m) => m.NotificationsRoutes
          ),
      },
      { path: 'profile', loadComponent: profile },
    ],
  },

  // Driver
  {
    path: 'driver',
    component: DriverLayout,
    canActivate: [authGuard, roleGuard],
    data: { roles: [Roles.Driver] },
    loadChildren: () =>
      import('./features/driver/driver.routes').then((m) => m.DriverRoutes),
  },
  
  // Customer (Individual Assignment)
  {
    path: 'customer',
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Customer'] },
    loadChildren: () =>
      import('./features/customer-service/customer-service.routes').then(
        (m) => m.CustomerServiceRoutes,
      ),
  },
  // 404
  {
    path: '**',
    component: PublicLayout,
    children: [{ path: '', loadComponent: notFound }],
  },
];