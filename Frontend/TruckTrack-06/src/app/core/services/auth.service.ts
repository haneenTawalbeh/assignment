import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import {
  Injectable,
  PLATFORM_ID,
  computed,
  inject,
  signal,
} from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

import { ApiEndpoints } from '../config/api-endpoints';
import {
  AuthResponse,
  ChangePasswordRequest,
  ForgotPasswordRequest,
  LoginRequest,
  ResetPasswordRequest,
} from '../models/auth.model';
import { Role, normalizeRole } from '../models/role.model';

export interface AuthSession {
  token: string;
  fullName: string;
  email: string;
  role: Role | string;
  mustChangePassword: boolean;
}

export interface RegisterCustomerRequest {
  fullName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber?: string | null;
}

interface JwtPayload {
  exp?: number;
}

const STORAGE_KEYS = {
  token: 'trucktrack_auth_token',
  session: 'trucktrack_auth_session',
} as const;

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly platformId = inject(PLATFORM_ID);
  private readonly isBrowser = isPlatformBrowser(this.platformId);

  private readonly sessionSignal = signal<AuthSession | null>(
    this.loadInitialSession(),
  );

  readonly session = this.sessionSignal.asReadonly();
  readonly token = computed(() => this.sessionSignal()?.token ?? null);
  readonly currentUser = computed(() => this.sessionSignal());
  readonly mustChangePassword = computed(
    () => this.sessionSignal()?.mustChangePassword ?? false,
  );

  readonly normalizedRole = computed<Role | null>(() =>
    normalizeRole(this.sessionSignal()?.role),
  );

  isAuthenticated(): boolean {
    const token = this.sessionSignal()?.token;
    return !!token && !this.isTokenExpired(token);
  }

  login(
    payload: LoginRequest,
    rememberMe = true,
  ): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(ApiEndpoints.auth.login, payload).pipe(
      tap((response) => {
        const session: AuthSession = {
          token: response.token,
          fullName: response.fullName,
          email: response.email,
          role: normalizeRole(response.role) ?? response.role,
          mustChangePassword: response.mustChangePassword,
        };

        this.persistSession(session, rememberMe);
        this.sessionSignal.set(session);
      }),
    );
  }

  registerCustomer(payload: RegisterCustomerRequest): Observable<AuthResponse> {
    const registerUrl =
      (ApiEndpoints.auth as { register?: string }).register ??
      `${ApiEndpoints.auth.login.replace(/\/login$/i, '')}/register`;

    return this.http.post<AuthResponse>(registerUrl, payload);
  }

  changePassword(payload: ChangePasswordRequest): Observable<void> {
    return this.http
      .post<void>(ApiEndpoints.auth.changePassword, payload)
      .pipe(
        tap(() => {
          this.markPasswordChanged();
        }),
      );
  }

  forgotPassword(payload: ForgotPasswordRequest): Observable<void> {
    const forgotUrl =
      (ApiEndpoints.auth as { forgotPassword?: string }).forgotPassword ??
      `${ApiEndpoints.auth.login.replace(/\/login$/i, '')}/forgot-password`;

    return this.http.post<void>(forgotUrl, payload);
  }

  resetPassword(payload: ResetPasswordRequest): Observable<void> {
    const resetUrl =
      (ApiEndpoints.auth as { resetPassword?: string }).resetPassword ??
      `${ApiEndpoints.auth.login.replace(/\/login$/i, '')}/reset-password`;

    return this.http.post<void>(resetUrl, payload);
  }

  markPasswordChanged(): void {
    const current = this.sessionSignal();
    if (!current) return;

    const updated: AuthSession = {
      ...current,
      mustChangePassword: false,
    };

    this.sessionSignal.set(updated);

    const storage = this.detectStorage();

    try {
      storage?.setItem(STORAGE_KEYS.session, JSON.stringify(updated));
    } catch {
      // تجاهل أخطاء التخزين في البيئات المقيدة
    }
  }

  hasRole(...allowedRoles: Role[]): boolean {
    const role = this.normalizedRole();
    if (!role) return false;

    return allowedRoles.includes(role);
  }

  getHomeRouteForRole(role?: Role | string | null): string {
    const normalized = normalizeRole(role ?? this.sessionSignal()?.role);

    switch (normalized) {
      case 'Admin':
        return '/admin/dashboard';
      case 'Dispatcher':
        return '/dispatcher/dashboard';
      case 'Driver':
        return '/driver/dashboard';
      case 'Customer':
        return '/customer/services';
      default:
        return '/auth/login';
    }
  }

  logout(redirectToLogin = true): void {
    this.clearStorage();
    this.sessionSignal.set(null);

    if (redirectToLogin) {
      void this.router.navigate(['/auth/login']);
    }
  }

  private isTokenExpired(token: string): boolean {
    const parts = token.split('.');
    if (parts.length !== 3) return true;

    try {
      const base64 = parts[1]
        .replace(/-/g, '+')
        .replace(/_/g, '/');

      const padded = base64.padEnd(
        base64.length + ((4 - (base64.length % 4)) % 4),
        '=',
      );

      const json = this.decodeBase64(padded);
      const payload = JSON.parse(json) as JwtPayload;

      if (typeof payload.exp !== 'number') return false;

      const nowSeconds = Math.floor(Date.now() / 1000);
      return payload.exp <= nowSeconds;
    } catch {
      return true;
    }
  }

  private decodeBase64(value: string): string {
    if (typeof atob === 'function') {
      return atob(value);
    }

    const nodeBuffer = (
      globalThis as {
        Buffer?: { from: (s: string, enc: string) => { toString: (enc: string) => string } };
      }
    ).Buffer;

    return nodeBuffer ? nodeBuffer.from(value, 'base64').toString('utf8') : '';
  }

  private persistSession(
    session: AuthSession,
    rememberMe: boolean,
  ): void {
    this.clearStorage();

    if (!this.isBrowser) return;

    try {
      const targetStorage = rememberMe ? localStorage : sessionStorage;

      targetStorage.setItem(STORAGE_KEYS.token, session.token);
      targetStorage.setItem(
        STORAGE_KEYS.session,
        JSON.stringify(session),
      );
    } catch {
      // تجاهل أخطاء التخزين في البيئات المقيدة
    }
  }

  private detectStorage(): Storage | null {
    if (!this.isBrowser) return null;

    try {
      if (localStorage.getItem(STORAGE_KEYS.token)) {
        return localStorage;
      }

      if (sessionStorage.getItem(STORAGE_KEYS.token)) {
        return sessionStorage;
      }
    } catch {
      return null;
    }

    return null;
  }

  private clearStorage(): void {
    if (!this.isBrowser) return;

    try {
      localStorage.removeItem(STORAGE_KEYS.token);
      localStorage.removeItem(STORAGE_KEYS.session);

      sessionStorage.removeItem(STORAGE_KEYS.token);
      sessionStorage.removeItem(STORAGE_KEYS.session);
    } catch {
      // تجاهل أخطاء التخزين في البيئات المقيدة
    }
  }

  private loadInitialSession(): AuthSession | null {
    const storage = this.detectStorage();
    if (!storage) return null;

    try {
      const token = storage.getItem(STORAGE_KEYS.token);
      const rawSession = storage.getItem(STORAGE_KEYS.session);

      if (!token || this.isTokenExpired(token)) {
        this.clearStorage();
        return null;
      }

      if (rawSession) {
        const parsed = JSON.parse(rawSession) as AuthSession;

        if (parsed?.token) {
          return {
            ...parsed,
            role: normalizeRole(parsed.role) ?? parsed.role,
          };
        }
      }

      return {
        token,
        fullName: '',
        email: '',
        role: '',
        mustChangePassword: false,
      };
    } catch {
      this.clearStorage();
      return null;
    }
  }
}