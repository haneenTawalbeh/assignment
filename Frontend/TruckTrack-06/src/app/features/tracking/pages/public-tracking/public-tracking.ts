import { CommonModule, isPlatformBrowser } from '@angular/common';
import { HttpClient, HttpContext } from '@angular/common/http';
import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  PLATFORM_ID,
  ViewChild,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { finalize } from 'rxjs';
import { ApiEndpoints } from '../../../../core/config/api-endpoints';
import { SKIP_ERROR_TOAST } from '../../../../core/interceptors/error.interceptor';

type LeafletModule = typeof import('leaflet');
type LeafletMap = import('leaflet').Map;
type LeafletCircleMarker = import('leaflet').CircleMarker;

export interface PublicLocationDto {
  latitude: number;
  longitude: number;
  recordedAt: string | null;
}

export interface PublicStopDto {
  sequence: number;
  zoneName: string;
  latitude?: number;
  longitude?: number;
  arrivedAt: string | null;
}

export interface PublicTrackingResponseDto {
  reference?: string;
  status: string;
  expectedArrival: string;
  lastPosition?: PublicLocationDto | null;
  lastLatitude?: number | null;
  lastLongitude?: number | null;
  lastPingTime?: string | null;
  stops: PublicStopDto[];
}

export interface PublicTrackingDto {
  reference: string;
  status: string;
  expectedArrival: string;
  lastLatitude: number | null;
  lastLongitude: number | null;
  lastPingTime: string | null;
  stops: PublicStopDto[];
}

interface ApiErrorShape {
  status?: number;
  message?: string;
}

@Component({
  selector: 'app-public-tracking',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './public-tracking.html',
  styleUrl: './public-tracking.css',
})
export class PublicTracking implements OnInit, AfterViewInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);
  private readonly platformId = inject(PLATFORM_ID);
  private readonly isBrowser = isPlatformBrowser(this.platformId);

  @ViewChild('publicMapContainer') private mapContainer?: ElementRef<HTMLDivElement>;

  readonly tokenControl = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required],
  });

  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly expiredOrInvalid = signal(false);
  readonly tracking = signal<PublicTrackingDto | null>(null);
  readonly toastMessage = signal<string | null>(null);
  readonly toastVariant = signal<'info' | 'success' | 'danger' | 'warning'>('info');

  readonly hasLocation = computed(() => {
    const data = this.tracking();
    return (
      data?.lastLatitude != null &&
      data?.lastLongitude != null &&
      Number.isFinite(data.lastLatitude) &&
      Number.isFinite(data.lastLongitude)
    );
  });

  private leaflet: LeafletModule | null = null;
  private map: LeafletMap | null = null;
  private marker: LeafletCircleMarker | null = null;
  private viewReady = false;
  private destroyed = false;
  private pendingTrackingData: PublicTrackingDto | null = null;

  ngOnInit(): void {
    const tokenFromUrl =
      this.route.snapshot.queryParamMap.get('token') ??
      this.route.snapshot.paramMap.get('token');

    if (tokenFromUrl?.trim()) {
      this.tokenControl.setValue(tokenFromUrl.trim());
      this.trackShipment();
    }
  }

  ngAfterViewInit(): void {
    this.viewReady = true;
    void this.syncMapWithTracking(this.pendingTrackingData ?? this.tracking());
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    this.clearMarker();
    this.map?.remove();
    this.map = null;
  }

  trackShipment(): void {
    const token = this.tokenControl.value.trim();
    if (!token) {
      this.tokenControl.markAsTouched();
      this.showToast('Please enter a tracking token.', 'warning');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);
    this.expiredOrInvalid.set(false);

    const context = new HttpContext().set(SKIP_ERROR_TOAST, true);

    this.http
      .get<PublicTrackingResponseDto>(ApiEndpoints.publicTracking.byToken(token), { context })
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (raw) => {
          const lastLat = raw.lastPosition?.latitude ?? raw.lastLatitude ?? null;
          const lastLng = raw.lastPosition?.longitude ?? raw.lastLongitude ?? null;
          const lastTime = raw.lastPosition?.recordedAt ?? raw.lastPingTime ?? null;

          const normalized: PublicTrackingDto = {
            reference: raw.reference?.trim() || token.slice(0, 10),
            status: raw.status,
            expectedArrival: raw.expectedArrival,
            lastLatitude: lastLat,
            lastLongitude: lastLng,
            lastPingTime: lastTime,
            stops: (raw.stops ?? []).slice().sort((a, b) => a.sequence - b.sequence),
          };

          this.pendingTrackingData = normalized;
          this.tracking.set(normalized);
          this.showToast(`Loaded tracking status for ${normalized.reference}.`, 'info');
          setTimeout(() => void this.syncMapWithTracking(normalized), 0);
        },
        error: (err: ApiErrorShape) => {
          this.pendingTrackingData = null;
          this.tracking.set(null);
          this.clearMarker();

          if (err?.status === 404 || err?.status === 410) {
            this.expiredOrInvalid.set(true);
            this.errorMessage.set(
              'This tracking link is invalid or has expired (links stop working 24 hours after the trip is Completed).'
            );
          } else {
            this.errorMessage.set(err?.message || 'Unable to load shipment tracking details.');
          }
          this.showToast(this.errorMessage()!, 'danger');
        },
      });
  }

  statusBadgeClass(status: string | undefined): string {
    switch ((status ?? '').toLowerCase()) {
      case 'intransit':
        return 'bg-success';
      case 'delivered':
      case 'completed':
        return 'bg-primary';
      case 'dispatched':
        return 'bg-info text-dark';
      case 'cancelled':
        return 'bg-danger';
      default:
        return 'bg-secondary';
    }
  }

  dismissToast(): void {
    this.toastMessage.set(null);
  }

  private async ensureMap(): Promise<{ L: LeafletModule; map: LeafletMap } | null> {
    if (!this.isBrowser || this.destroyed || !this.viewReady) return null;
    const container = this.mapContainer?.nativeElement;
    if (!container) return null;

    if (!this.leaflet) {
      const mod = await import('leaflet');
      this.leaflet = (mod as unknown as { default?: LeafletModule }).default ?? mod;
      if (this.destroyed || !this.mapContainer?.nativeElement) return null;
    }

    const L = this.leaflet;

    if (!this.map) {
      this.map = L.map(container, {
        center: [31.9539, 35.9106],
        zoom: 7,
      });

      L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; OpenStreetMap contributors',
      }).addTo(this.map);
    }

    setTimeout(() => this.map?.invalidateSize(), 0);
    return { L, map: this.map };
  }

  private clearMarker(): void {
    this.marker?.remove();
    this.marker = null;
  }

  private async syncMapWithTracking(data: PublicTrackingDto | null): Promise<void> {
    const ctx = await this.ensureMap();
    if (!ctx || this.destroyed) return;

    const { L, map } = ctx;

    if (
      !data ||
      data.lastLatitude == null ||
      data.lastLongitude == null ||
      !Number.isFinite(data.lastLatitude) ||
      !Number.isFinite(data.lastLongitude)
    ) {
      this.clearMarker();
      return;
    }

    const latLng: [number, number] = [data.lastLatitude, data.lastLongitude];
    const popupHtml = `
      <div class="small">
        <strong>${data.reference}</strong><br/>
        Status: ${data.status}<br/>
        Coords: ${data.lastLatitude.toFixed(4)}, ${data.lastLongitude.toFixed(4)}
      </div>
    `;

    if (this.marker) {
      this.marker.setLatLng(latLng).setPopupContent(popupHtml);
    } else {
      this.marker = L.circleMarker(latLng, {
        radius: 9,
        color: '#0f172a',
        fillColor: '#0ea5e9',
        fillOpacity: 0.95,
        weight: 2,
      })
        .bindPopup(popupHtml)
        .addTo(map);
    }

    map.setView(latLng, Math.max(map.getZoom(), 11), { animate: true });
    this.marker.openPopup();
  }

  private showToast(
    message: string,
    variant: 'info' | 'success' | 'danger' | 'warning' = 'info'
  ): void {
    this.toastVariant.set(variant);
    this.toastMessage.set(message);
  }
}