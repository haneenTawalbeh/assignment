import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SKIP_ERROR_TOAST } from '../interceptors/error.interceptor';

export type QueryParamValue = string | number | boolean | null | undefined;

export interface ApiOptions {
  params?: Record<string, QueryParamValue>;
  skipErrorToast?: boolean;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = this.normalizeBaseUrl(environment.apiUrl);

  get<T>(path: string, options: ApiOptions = {}): Observable<T> {
    return this.http.get<T>(this.resolveUrl(path), this.toHttp(options));
  }

  getFile(path: string, options: ApiOptions = {}): Observable<Blob> {
    return this.http.get(this.resolveUrl(path), {
      ...this.toHttp(options),
      responseType: 'blob',
    });
  }

  post<T>(path: string, body: unknown, options: ApiOptions = {}): Observable<T> {
    return this.http.post<T>(this.resolveUrl(path), body, this.toHttp(options));
  }

  put<T>(path: string, body: unknown, options: ApiOptions = {}): Observable<T> {
    return this.http.put<T>(this.resolveUrl(path), body, this.toHttp(options));
  }

  patch<T>(path: string, body: unknown = {}, options: ApiOptions = {}): Observable<T> {
    return this.http.patch<T>(this.resolveUrl(path), body, this.toHttp(options));
  }

  delete<T>(path: string, options: ApiOptions = {}): Observable<T> {
    return this.http.delete<T>(this.resolveUrl(path), this.toHttp(options));
  }

  private resolveUrl(path: string): string {
    const trimmed = path.trim();

    // If a duplicate base URL was accidentally prepended, extract the inner URL.
    const duplicatedMatch = trimmed.match(/^(https?:\/\/[^/]+\/api\/)(https?:\/\/.+)$/i);
    if (duplicatedMatch) {
      return duplicatedMatch[2];
    }

    if (/^https?:\/\//i.test(trimmed)) {
      return trimmed;
    }

    const cleanPath = trimmed.replace(/^\/+/, '');
    return `${this.baseUrl}/${cleanPath}`;
  }

  private normalizeBaseUrl(url: string): string {
    return (url ?? '').replace(/\/+$/, '');
  }

  private toHttp(options: ApiOptions) {
    let params = new HttpParams();
    if (options.params) {
      for (const [key, value] of Object.entries(options.params)) {
        if (value === undefined || value === null) continue;
        params = params.set(key, String(value));
      }
    }

    return {
      params,
      context: new HttpContext().set(SKIP_ERROR_TOAST, options.skipErrorToast ?? false),
    };
  }
}