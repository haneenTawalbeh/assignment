import { CommonModule } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { Subject, finalize, switchMap } from 'rxjs';
import { ApiEndpoints } from '../../../../core/config/api-endpoints';
import { PagedResult } from '../../../../core/models/pagination.model';

export const AuditActions = {
  UserRoleChanged: 'UserRoleChanged',
  UserDeactivated: 'UserDeactivated',
  UserActivated: 'UserActivated',
  TripCreated: 'TripCreated',
  TripAssigned: 'TripAssigned',
  TripCancelled: 'TripCancelled',
  AlertResolved: 'AlertResolved',
  CustomerCreated: 'CustomerCreated',
  CustomerUpdated: 'CustomerUpdated',
  CustomerDeleted: 'CustomerDeleted',
  CustomerDeactivated: 'CustomerDeactivated',
  ZoneCreated: 'ZoneCreated',
  ZoneUpdated: 'ZoneUpdated',
  ZoneDeleted: 'ZoneDeleted',
} as const;
export type AuditAction = (typeof AuditActions)[keyof typeof AuditActions];
export const AUDIT_ACTIONS: readonly AuditAction[] = Object.values(AuditActions);

export const AuditEntities = {
  User: 'User',
  Trip: 'Trip',
  Alert: 'Alert',
  Customer: 'Customer',
  Zone: 'Zone',
} as const;
export type AuditEntity = (typeof AuditEntities)[keyof typeof AuditEntities];
export const AUDIT_ENTITIES: readonly AuditEntity[] = Object.values(AuditEntities);

export interface AuditLogDto {
  id: number;
  userId: number | null;
  action: string;
  entityName: string;
  entityId: string;
  details: string | null;
  timestamp: string;
}

export interface FilterOption {
  label: string;
  value: string;
}

@Component({
  selector: 'app-audit-log',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './audit-log.html',
  styleUrl: './audit-log.css',
})
export class AuditLogComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly apiUrl = ApiEndpoints.auditLogs.base;
  private readonly reload$ = new Subject<void>();

  readonly logs = signal<AuditLogDto[]>([]);
  readonly totalCount = signal(0);
  readonly page = signal(1);
  readonly pageSize = signal(25);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly auditActions = AUDIT_ACTIONS;
  readonly auditEntities = AUDIT_ENTITIES;

  readonly dateRangeOptions: readonly FilterOption[] = [
    { label: 'All Dates', value: '' },
    { label: 'Last 24 Hours', value: '24h' },
    { label: 'Last 7 Days', value: '7d' },
    { label: 'Last 30 Days', value: '30d' },
  ];

  userId: string | number | null = '';
  systemOnly = false;
  action: AuditAction | '' = '';
  entityName: AuditEntity | '' = '';
  dateRange = '';

  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize())));

  constructor() {
    this.reload$
      .pipe(
        switchMap(() => {
          this.loading.set(true);
          this.error.set(null);

          const params = this.buildParams();
          return this.http.get<PagedResult<AuditLogDto>>(this.apiUrl, { params }).pipe(
            finalize(() => this.loading.set(false))
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (res) => {
          const items = res.items ?? [];
          const displayed = this.systemOnly ? items.filter((x) => x.userId === null) : items;

          this.logs.set(displayed);
          this.totalCount.set(res.totalCount ?? 0);
        },
        error: (err) => {
          this.error.set(
            err?.error?.detail ??
              err?.error?.message ??
              err?.message ??
              'Failed to load audit logs.'
          );
          this.logs.set([]);
          this.totalCount.set(0);
        },
      });
  }

  ngOnInit(): void {
    this.load();
  }

  applyFilter(): void {
    this.page.set(1);
    this.load();
  }

  onFilterChange(): void {
    this.page.set(1);
    this.load();
  }

  onSystemOnlyChange(): void {
    if (this.systemOnly) {
      this.userId = '';
    }
    this.page.set(1);
    this.load();
  }

  resetFilter(): void {
    this.userId = '';
    this.systemOnly = false;
    this.action = '';
    this.entityName = '';
    this.dateRange = '';
    this.page.set(1);
    this.pageSize.set(25);
    this.load();
  }

  changePage(next: number): void {
    if (next < 1 || next > this.totalPages() || next === this.page()) return;
    this.page.set(next);
    this.load();
  }

  changePageSize(size: number | string): void {
    const clamped = Math.min(Math.max(Number(size) || 25, 1), 50);
    this.pageSize.set(clamped);
    this.page.set(1);
    this.load();
  }

  load(): void {
    this.reload$.next();
  }

  private buildParams(): HttpParams {
    let params = new HttpParams()
      .set('page', String(this.page()))
      .set('pageSize', String(this.pageSize()));

    const trimmedUserId = String(this.userId ?? '').trim();
    const uid = Number(trimmedUserId);
    if (!this.systemOnly && trimmedUserId !== '' && Number.isInteger(uid) && uid > 0) {
      params = params.set('userId', String(uid));
    }

    if (this.action) {
      params = params.set('action', this.action);
    }

    if (this.entityName) {
      params = params.set('entityName', this.entityName);
    }

    const range = this.getDateRangeUtc();
    if (range) {
      params = params.set('from', range.from).set('to', range.to);
    }

    return params;
  }

  private getDateRangeUtc(): { from: string; to: string } | null {
    if (!this.dateRange) return null;

    const now = new Date();
    const hoursMap: Record<string, number> = {
      '24h': 24,
      '7d': 24 * 7,
      '30d': 24 * 30,
    };

    const hours = hoursMap[this.dateRange];
    if (!hours) return null;

    return {
      from: new Date(now.getTime() - hours * 60 * 60 * 1000).toISOString(),
      to: now.toISOString(),
    };
  }
}