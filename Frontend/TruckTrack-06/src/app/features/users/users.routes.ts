import { Routes } from '@angular/router';

export const UsersRoutes: Routes = [
    { path: '', loadComponent: () => import('./pages/users-list/users-list').then((m) => m.UsersList) },
];
