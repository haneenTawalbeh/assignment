import { CommonModule } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { catchError, finalize, of } from 'rxjs';
import { ApiEndpoints } from '../../../../core/config/api-endpoints';
import { ApiService } from '../../../../core/services/api.service';

export interface AlertTypeCountDto {
  alertType: string;
  count: number;
}

export interface DriverDashboardDto {
  tripsThisMonth: number;
  onTimeRate: number;
  alertsByType: AlertTypeCountDto[];
}

type DashboardTab = 'alerts' | 'goal';

@Component({
  selector: 'app-driver-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './driver-dashboard.html',
  styleUrl: './driver-dashboard.css',
})
export class DriverDashboard implements OnInit {
  private readonly api = inject(ApiService);

  private readonly speedingAllowance = 4;

  protected readonly loading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly summary = signal<DriverDashboardDto>({
    tripsThisMonth: 0,
    onTimeRate: 0,
    alertsByType: [],
  });

  protected readonly activeTab = signal<DashboardTab>('alerts');
  protected readonly selectedAlertType = signal<string | null>(null);
  protected readonly targetOnTimeRate = signal(95);

  protected readonly totalAlerts = computed(() =>
    this.summary().alertsByType.reduce((sum, item) => sum + item.count, 0)
  );

  protected readonly speedingCount = computed(
    () =>
      this.summary().alertsByType.find((x) => x.alertType === 'Speeding')?.count ?? 0
  );

  protected readonly remainingSpeedingAllowance = computed(() =>
    Math.max(0, this.speedingAllowance - this.speedingCount())
  );

  protected readonly speedingMeterPercent = computed(() =>
    Math.min(100, Math.round((this.speedingCount() / this.speedingAllowance) * 100))
  );

  protected readonly safetyLevel = computed<'safe' | 'grace' | 'critical'>(() => {
    const count = this.speedingCount();
    if (count === 0) return 'safe';
    if (count < this.speedingAllowance) return 'grace';
    return 'critical';
  });

  protected readonly selectedAlertItem = computed(() => {
    const selected = this.selectedAlertType();
    if (!selected) return null;
    return this.summary().alertsByType.find((x) => x.alertType === selected) ?? null;
  });

  protected readonly rateGap = computed(
    () => this.targetOnTimeRate() - this.summary().onTimeRate
  );

  protected readonly estimatedExtraOnTimeTrips = computed(() => {
    const gap = this.rateGap();
    if (gap <= 0) return 0;
    return Math.max(1, Math.ceil((gap / 100) * Math.max(1, this.summary().tripsThisMonth)));
  });

  ngOnInit(): void {
    this.loadDashboard();
  }

  protected loadDashboard(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    const endpoint = this.normalizeDashboardEndpoint(ApiEndpoints.dashboard.driver);

    this.api
      .get<DriverDashboardDto>(endpoint)
      .pipe(
        catchError((err: { message?: string; error?: { detail?: string; title?: string } }) => {
          this.errorMessage.set(
            err?.error?.detail ||
              err?.error?.title ||
              err?.message ||
              'Failed to load driver dashboard.'
          );
          return of<DriverDashboardDto>({
            tripsThisMonth: 0,
            onTimeRate: 0,
            alertsByType: [],
          });
        }),
        finalize(() => this.loading.set(false))
      )
      .subscribe((data) => {
        const normalizedAlerts = (data.alertsByType ?? []).map((item) => ({
          alertType: String(item.alertType),
          count: item.count ?? 0,
        }));

        this.summary.set({
          tripsThisMonth: data.tripsThisMonth ?? 0,
          onTimeRate: data.onTimeRate ?? 0,
          alertsByType: normalizedAlerts,
        });
      });
  }

  protected toggleAlertType(alertType: string): void {
    this.selectedAlertType.update((current) => (current === alertType ? null : alertType));
  }

  protected tipForAlertType(alertType: string): string {
    if (alertType === 'Speeding') {
      return `Allowance: ${this.remainingSpeedingAllowance()} of ${this.speedingAllowance} grace alerts left before critical status.`;
    }
    if (alertType === 'RestrictedZone') {
      return 'Verify approved corridors before starting GPS sharing so restricted geofences are avoided.';
    }
    return 'Check notification details for any dispatcher notes or follow-up instructions.';
  }

  private normalizeDashboardEndpoint(rawUrl: string): string {
    const duplicatedMatch = rawUrl.match(/^(https?:\/\/[^/]+\/api\/)(https?:\/\/.+)$/i);
    if (duplicatedMatch) {
      return duplicatedMatch[2];
    }
    return rawUrl;
  }
}