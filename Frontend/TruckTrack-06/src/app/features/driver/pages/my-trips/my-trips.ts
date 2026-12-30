import { CommonModule } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { environment } from '../../../../../environments/environment';
import { ApiEndpoints } from '../../../../core/config/api-endpoints';

export type TripStatus =
  | 'Planned'
  | 'Dispatched'
  | 'InTransit'
  | 'Delivered'
  | 'Completed'
  | 'Cancelled';

export interface DriverTripItem {
  id: number;
  reference: string;
  customerName: string;
  stopsSummary?: string;
  status: TripStatus | string;
}

interface PagedTripsResponse {
  items?: DriverTripItem[];
  Items?: DriverTripItem[];
}

export interface LocationPingRequest {
  tripId: number;
  latitude: number;
  longitude: number;
  speedKmh: number;
}

interface LastPingInfo {
  latitude: number;
  longitude: number;
  speedKmh: number | null;
  recordedAt: string;
}

@Component({
  selector: 'app-my-trips',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './my-trips.html',
  styleUrl: './my-trips.css',
})
export class MyTrips implements OnInit, OnDestroy {
  private readonly http = inject(HttpClient);

  protected readonly loading = signal(false);
  protected readonly startingTripId = signal<number | null>(null);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly statusMessage = signal<string | null>(null);

  protected readonly gpsActive = signal(false);
  protected readonly activeGpsTripId = signal<number | null>(null);
  protected readonly gpsError = signal<string | null>(null);
  protected readonly lastPing = signal<LastPingInfo | null>(null);

  protected readonly trips = signal<DriverTripItem[]>([]);

  private gpsTimerId: ReturnType<typeof setInterval> | null = null;
  private readonly gpsIntervalMs = environment.geolocationIntervalMs ?? 10_000;

  ngOnInit(): void {
    this.loadMyTrips();
  }

  ngOnDestroy(): void {
    this.stopDriverGps();
  }

  protected loadMyTrips(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    const params = new HttpParams().set('page', '1').set('pageSize', '20');

    this.http
      .get<PagedTripsResponse | DriverTripItem[]>(ApiEndpoints.trips.my, { params })
      .subscribe({
        next: (response) => {
          const items = Array.isArray(response)
            ? response
            : (response?.items ?? response?.Items ?? []);
          this.trips.set(items);
          this.loading.set(false);
        },
        error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
          this.loading.set(false);
          this.errorMessage.set(
            err?.error?.detail ||
              err?.error?.title ||
              err?.message ||
              'Failed to load your trips.'
          );
        },
      });
  }

  protected startTrip(trip: DriverTripItem): void {
    if (trip.status !== 'Dispatched' || this.startingTripId() !== null) {
      return;
    }

    this.startingTripId.set(trip.id);
    this.errorMessage.set(null);

    this.http.post(ApiEndpoints.trips.start(trip.id), {}).subscribe({
      next: () => {
        this.startingTripId.set(null);
        this.trips.update((list) =>
          list.map((item) =>
            item.id === trip.id ? { ...item, status: 'InTransit' } : item
          )
        );
        this.statusMessage.set(`Trip ${trip.reference} started (InTransit).`);

        if (!this.isTripGpsActive(trip.id)) {
          this.startDriverGps(trip.id);
        }
      },
      error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
        this.startingTripId.set(null);
        this.errorMessage.set(
          err?.error?.detail ||
            err?.error?.title ||
            err?.message ||
            'Failed to start trip.'
        );
      },
    });
  }

  protected isTripGpsActive(tripId: number): boolean {
    return this.gpsActive() && this.activeGpsTripId() === tripId;
  }

  protected toggleDriverGps(tripId?: number): void {
    const targetTripId =
      tripId ??
      this.trips().find((t) => t.status === 'InTransit')?.id ??
      this.trips()[0]?.id;

    if (!targetTripId) {
      this.gpsError.set('No trip available for GPS sharing.');
      return;
    }

    if (this.isTripGpsActive(targetTripId)) {
      this.stopDriverGps();
      this.statusMessage.set('GPS sharing stopped.');
      return;
    }

    this.startDriverGps(targetTripId);
    this.statusMessage.set('GPS sharing started (every 10s).');
  }

  private startDriverGps(tripId: number): void {
    this.stopDriverGps();
    this.activeGpsTripId.set(tripId);
    this.gpsActive.set(true);
    this.gpsError.set(null);

    this.sendCurrentPosition(tripId);
    this.gpsTimerId = setInterval(() => {
      this.sendCurrentPosition(tripId);
    }, this.gpsIntervalMs);
  }

  private stopDriverGps(): void {
    if (this.gpsTimerId !== null) {
      clearInterval(this.gpsTimerId);
      this.gpsTimerId = null;
    }
    this.activeGpsTripId.set(null);
    this.gpsActive.set(false);
  }

  private sendCurrentPosition(tripId: number): void {
    if (typeof navigator === 'undefined' || !('geolocation' in navigator)) {
      this.gpsError.set('Geolocation is not supported in this browser.');
      return;
    }

    navigator.geolocation.getCurrentPosition(
      (position) => {
        const speedKmh =
          position.coords.speed !== null && !Number.isNaN(position.coords.speed)
            ? Math.round(position.coords.speed * 3.6 * 10) / 10
            : 0;

        const payload: LocationPingRequest = {
          tripId,
          latitude: position.coords.latitude,
          longitude: position.coords.longitude,
          speedKmh,
        };

        this.http.post(ApiEndpoints.tracking.pings, payload).subscribe({
          next: () => {
            this.gpsError.set(null);
            this.lastPing.set({
              latitude: payload.latitude,
              longitude: payload.longitude,
              speedKmh: payload.speedKmh,
              recordedAt: new Date().toISOString(),
            });
          },
          error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
            this.gpsError.set(
              err?.error?.detail ||
                err?.error?.title ||
                err?.message ||
                'Failed to send GPS ping.'
            );
          },
        });
      },
      (err) => {
        this.gpsError.set(err.message || 'Unable to read GPS location.');
      },
      { enableHighAccuracy: true, timeout: 8000, maximumAge: 5000 }
    );
  }

  protected statusBadgeClass(status: string): string {
    switch (status) {
      case 'InTransit':
        return 'bg-primary';
      case 'Delivered':
      case 'Completed':
        return 'bg-success';
      case 'Cancelled':
        return 'bg-danger';
      case 'Dispatched':
        return 'bg-warning text-dark';
      default:
        return 'bg-secondary';
    }
  }
}