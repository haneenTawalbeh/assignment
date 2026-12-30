import { inject } from '@angular/core';
import { CanActivateFn, Router, UrlTree } from '@angular/router';
import { Role, normalizeRole } from '../models/role.model';
import { AuthService } from '../services/auth.service';

const AUTH_ROUTES = {
  login: '/auth/login',
  changePassword: '/auth/change-password',
} as const;

export const roleGuard: CanActivateFn = (route, state): boolean | UrlTree => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    authService.logout(false);
    return router.createUrlTree([AUTH_ROUTES.login], {
      queryParams: { returnUrl: state.url },
    });
  }

  const isChangePasswordRoute = state.url.startsWith(AUTH_ROUTES.changePassword);
  if (authService.mustChangePassword() && !isChangePasswordRoute) {
    return router.createUrlTree([AUTH_ROUTES.changePassword]);
  }

  const rawRoles = (route.data?.['roles'] as readonly (Role | string)[] | undefined) ?? [];
  if (rawRoles.length === 0) {
    return true;
  }

  const allowedRoles = rawRoles
    .map((r) => normalizeRole(r))
    .filter((r): r is Role => r !== null);

  if (authService.hasRole(...allowedRoles)) {
    return true;
  }

  return router.createUrlTree([authService.getHomeRouteForRole()]);
};