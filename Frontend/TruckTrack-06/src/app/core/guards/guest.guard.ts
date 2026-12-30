import { inject } from '@angular/core';
import { CanActivateFn, Router, UrlTree } from '@angular/router';
import { AuthService } from '../services/auth.service';

const AUTH_ROUTES = {
  changePassword: '/auth/change-password',
} as const;

export const guestGuard: CanActivateFn = (): boolean | UrlTree => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return true;
  }

  if (!authService.normalizedRole()) {
    authService.logout(false);
    return true;
  }

  if (authService.mustChangePassword()) {
    return router.createUrlTree([AUTH_ROUTES.changePassword]);
  }

  return router.createUrlTree([authService.getHomeRouteForRole()]);
};