
import { HttpParams } from '@angular/common/http';
import { EMPTY, Observable, expand, map, reduce } from 'rxjs';

import { PagedResult } from '../models/pagination.model';

export type QueryValue = string | number | boolean | null | undefined;
export type Params = Record<string, string | number | boolean>;

export function cleanParams(
  params?: Record<string, QueryValue> | object | null,
): Params {
  if (!params) return {};

  const cleaned: Params = {};

  for (const [key, value] of Object.entries(
    params as Record<string, QueryValue>,
  )) {
    if (value === null || value === undefined) continue;

    if (typeof value === 'string' && value.trim() === '') {
      continue;
    }

    cleaned[key] = value;
  }

  return cleaned;
}

export function toHttpParams(
  params?: Record<string, QueryValue> | object | null,
): HttpParams {
  let httpParams = new HttpParams();
  const cleaned = cleanParams(params);

  for (const [key, value] of Object.entries(cleaned)) {
    httpParams = httpParams.set(key, String(value));
  }

  return httpParams;
}

export function fetchAll<T>(
  load: (page: number) => Observable<PagedResult<T>>,
): Observable<T[]> {
  return load(1).pipe(
    expand((result) =>
      result.pageNumber < result.totalPages
        ? load(result.pageNumber + 1)
        : EMPTY,
    ),
    map((result) => result.items),
    reduce((all, items) => all.concat(items), [] as T[]),
  );
}
