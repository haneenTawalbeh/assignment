import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  ViewChild,
  computed,
  inject,
  signal,
} from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as L from 'leaflet';
import { finalize } from 'rxjs';
import { ApiEndpoints } from '../../../../core/config/api-endpoints';
import { AuthService } from '../../../../core/services/auth.service';
import { SignalRService } from '../../../../core/services/signalr.service';

export interface LiveTruckUpdateDto {
  tripId: number;
  tripReference: string;
  truckId: number;
  plateNumber: string;
  driverName: string;
  latitude: number;
  longitude: number;
  speedKmh: number;
  hasOpenAlert: boolean;
  lastUpdated: string;
}

type ConnectionState = 'Live' | 'Reconnecting' | 'Disconnected';

@Component({
  selector: 'app-live-map',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './live-map.html',
  styleUrl: './live-map.css',
})
export class LiveMap implements AfterViewInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly authService = inject(AuthService);
  private readonly signalRService = inject(SignalRService);

  @ViewChild('liveMapContainer') private mapContainer?: ElementRef<HTMLDivElement>;

  protected readonly trucks = signal<LiveTruckUpdateDto[]>([]);
  protected readonly selectedTripId = signal<number | null>(null);
  protected readonly loading = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly connectionState = signal<ConnectionState>('Disconnected');

  protected readonly openAlertsCount = computed(
    () => this.trucks().filter((t) => t.hasOpenAlert).length
  );

  private map: L.Map | null = null;
  private markers = new Map<number, L.CircleMarker>();
  private hasFittedOnce = false;
  private unsubscribeSignalR: (() => void) | null = null;
  private destroyed = false;

  ngAfterViewInit(): void {
    this.initMap();
    this.loadInitialLocations();
    void this.connectLiveStream();
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    this.unsubscribeSignalR?.();
    this.unsubscribeSignalR = null;
    this.map?.remove();
    this.map = null;
    this.markers.clear();
  }

  protected loadInitialLocations(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.http
      .get<LiveTruckUpdateDto[]>(ApiEndpoints.tracking.live)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (list) => {
          const valid = (list ?? []).filter(
            (t) => Number.isFinite(t.latitude) && Number.isFinite(t.longitude)
          );
          this.trucks.set(valid);
          this.syncMarkers(valid, !this.hasFittedOnce);
        },
        error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
          this.errorMessage.set(
            err?.error?.detail ||
              err?.error?.title ||
              err?.message ||
              'Failed to load live truck locations.'
          );
        },
      });
  }

  protected focusTruck(truck: LiveTruckUpdateDto): void {
    this.selectedTripId.set(truck.tripId);
    if (!this.map) return;

    this.map.setView([truck.latitude, truck.longitude], Math.max(this.map.getZoom(), 11), {
      animate: true,
    });
    this.markers.get(truck.tripId)?.openPopup();
  }

  private initMap(): void {
    if (!this.mapContainer?.nativeElement || this.map) return;

    // مركز افتراضي على الأردن
    this.map = L.map(this.mapContainer.nativeElement, {
      center: [31.9539, 35.9106],
      zoom: 7,
    });

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; OpenStreetMap contributors',
    }).addTo(this.map);

    setTimeout(() => this.map?.invalidateSize(), 0);
  }

  private async connectLiveStream(): Promise<void> {
    this.connectionState.set('Reconnecting');

    try {
      const hub = await this.signalRService.connectTracking(() => this.authService.token());
      if (this.destroyed || !hub) {
        this.connectionState.set('Disconnected');
        return;
      }

      this.connectionState.set('Live');

      const onLocationUpdated = (update: LiveTruckUpdateDto) => {
        if (this.destroyed) return;
        if (!Number.isFinite(update.latitude) || !Number.isFinite(update.longitude)) {
          return;
        }

        this.trucks.update((current) => {
          const index = current.findIndex((item) => item.tripId === update.tripId);
          if (index === -1) {
            return [update, ...current];
          }
          const copy = [...current];
          copy[index] = update;
          return copy;
        });

        this.upsertMarker(update);
      };

      const onReconnecting = () => {
        if (!this.destroyed) {
          this.connectionState.set('Reconnecting');
        }
      };

      const onReconnected = () => {
        if (this.destroyed) return;
        this.connectionState.set('Live');
        this.loadInitialLocations();
      };

      const onClose = () => {
        if (!this.destroyed) {
          this.connectionState.set('Disconnected');
        }
      };

      hub.on('LocationUpdated', onLocationUpdated);
      hub.onreconnecting(onReconnecting);
      hub.onreconnected(onReconnected);
      hub.onclose(onClose);

      this.unsubscribeSignalR = () => {
        hub.off('LocationUpdated', onLocationUpdated);
      };
    } catch {
      if (!this.destroyed) {
        this.connectionState.set('Disconnected');
      }
    }
  }

  private syncMarkers(list: LiveTruckUpdateDto[], fitBounds: boolean): void {
    if (!this.map) return;

    const activeTripIds = new Set(list.map((t) => t.tripId));
    for (const [tripId, marker] of this.markers.entries()) {
      if (!activeTripIds.has(tripId)) {
        marker.remove();
        this.markers.delete(tripId);
      }
    }

    for (const truck of list) {
      this.upsertMarker(truck);
    }

    if (fitBounds && list.length > 0) {
      const bounds = L.latLngBounds(list.map((t) => [t.latitude, t.longitude] as [number, number]));
      this.map.fitBounds(bounds, { padding: [32, 32], maxZoom: 13 });
      this.hasFittedOnce = true;
    }
  }

  private upsertMarker(truck: LiveTruckUpdateDto): void {
    if (!this.map) return;

    const color = truck.hasOpenAlert ? '#dc2626' : '#0ea5e9';
    const popupHtml = `
      <div class="small">
        <strong>${truck.plateNumber}</strong> (${truck.tripReference})<br/>
        Driver: ${truck.driverName || 'N/A'}<br/>
        Speed: <strong>${truck.speedKmh} km/h</strong><br/>
        Alert: <span style="color:${color};font-weight:600">${truck.hasOpenAlert ? 'Open Alert' : 'Normal'}</span><br/>
        Updated: ${new Date(truck.lastUpdated).toLocaleTimeString()}
      </div>
    `;

    const existing = this.markers.get(truck.tripId);
    if (existing) {
      existing.setLatLng([truck.latitude, truck.longitude]);
      existing.setStyle({ color, fillColor: color });
      existing.setPopupContent(popupHtml);
      return;
    }

    const marker = L.circleMarker([truck.latitude, truck.longitude], {
      radius: 9,
      color,
      fillColor: color,
      fillOpacity: 0.9,
      weight: 2,
    })
      .bindPopup(popupHtml)
      .on('click', () => this.selectedTripId.set(truck.tripId))
      .addTo(this.map);

    this.markers.set(truck.tripId, marker);
  }
}