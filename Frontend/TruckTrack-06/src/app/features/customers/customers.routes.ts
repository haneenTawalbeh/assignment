import { Routes } from '@angular/router';

export const CustomersRoutes: Routes = [
    { path: '', loadComponent: () => import('./pages/customers-list/customers-list').then((m) => m.CustomersList) },
];
