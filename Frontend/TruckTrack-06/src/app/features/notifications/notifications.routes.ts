import { Routes } from '@angular/router';
import { NotificationsList } from './pages/notifications-list/notifications-list';

export const NotificationsRoutes: Routes = [
  {
    path: '',
    component: NotificationsList,
  },
];