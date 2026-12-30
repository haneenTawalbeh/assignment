import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
  inject,
  signal,
} from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import * as L from 'leaflet';
import { ApiEndpoints } from '../../../../core/config/api-endpoints';

export interface TripStopDetail {
  id: number;
  sequence: number;
  zoneName: string;
  zoneType?: string;
  latitude?: number;
  longitude?: number;
  arrivedAt?: string | null;
  receiverName?: string | null;
  podPhotoUrl?: string | null;
}

export interface TripAlertDetail {
  id: number;
  type: string;
  message: string;
  status: string;
  createdAt: string;
}

export interface RoutePingPoint {
  tripId?: number;
  latitude: number;
  longitude: number;
  speedKmh?: number;
  recordedAt?: string | null;
}

export interface DriverTripDetailDto {
  id: number;
  reference: string;
  status: string;
  customerName: string;
  customerPhone?: string | null;
  customerEmail?: string | null;
  truckPlateNumber?: string | null;
  truckModel?: string | null;
  plannedStart?: string | null;
  expectedArrival?: string | null;
  startedAt?: string | null;
  deliveredAt?: string | null;
  stops?: TripStopDetail[];
  tripStops?: TripStopDetail[];
  alerts?: TripAlertDetail[];
}

@Component({
  selector: 'app-trip-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './trip-details.html',
  styleUrl: './trip-details.css',
})
export class TripDetails implements OnInit, AfterViewInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);

  @ViewChild('tripMap') private readonly mapContainer?: ElementRef<HTMLDivElement>;

  protected readonly tripId = signal<number>(0);
  protected readonly loading = signal(false);
  protected readonly starting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly statusMessage = signal<string | null>(null);
  protected readonly trip = signal<DriverTripDetailDto | null>(null);
  protected readonly stops = signal<TripStopDetail[]>([]);
  protected readonly alerts = signal<TripAlertDetail[]>([]);
  protected readonly routePoints = signal<RoutePingPoint[]>([]);
  protected readonly arrivingStopId = signal<number | null>(null);

  private map: L.Map | null = null;
  private routeLayer: L.LayerGroup | null = null;
  private viewReady = false;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.errorMessage.set('Invalid trip ID.');
      return;
    }
    this.tripId.set(id);
    this.loadTripDetails(id);
    this.loadRouteHistory(id);
  }

  ngAfterViewInit(): void {
    this.viewReady = true;
    this.initOrUpdateMap();
  }

  ngOnDestroy(): void {
    this.map?.remove();
    this.map = null;
  }

  protected reload(): void {
    const id = this.tripId();
    if (!id) return;
    this.loadTripDetails(id);
    this.loadRouteHistory(id);
  }

  protected startTrip(): void {
    const current = this.trip();
    if (!current || current.status !== 'Dispatched' || this.starting()) return;

    this.starting.set(true);
    this.errorMessage.set(null);

    this.http.post(ApiEndpoints.trips.start(current.id), {}).subscribe({
      next: () => {
        this.starting.set(false);
        this.statusMessage.set(`Trip ${current.reference} started (InTransit).`);
        this.loadTripDetails(current.id);
      },
      error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
        this.starting.set(false);
        this.errorMessage.set(
          err?.error?.detail || err?.error?.title || err?.message || 'Failed to start trip.'
        );
      },
    });
  }

  protected markStopArrived(stop: TripStopDetail): void {
  const current = this.trip();

  if (
    !current ||
    current.status !== 'InTransit' ||
    stop.arrivedAt ||
    this.arrivingStopId() !== null
  ) {
    return;
  }

  this.arrivingStopId.set(stop.id);
  this.errorMessage.set(null);
  this.statusMessage.set(null);

  this.http
    .post<TripStopDetail>(
      ApiEndpoints.tripStops.arrive(current.id, stop.id),
      {}
    )
    .subscribe({
      next: (updatedStop) => {
        this.stops.update((list) =>
          list.map((s) =>
            s.id === updatedStop.id ? updatedStop : s
          )
        );

        this.arrivingStopId.set(null);
        this.statusMessage.set(
          `Stop #${updatedStop.sequence} marked as arrived successfully.`
        );

        this.initOrUpdateMap();
      },

      error: (err: {
        message?: string;
        error?: { detail?: string; title?: string };
      }) => {
        this.arrivingStopId.set(null);

        this.errorMessage.set(
          err?.error?.detail ||
          err?.error?.title ||
          err?.message ||
          'Failed to mark stop as arrived.'
        );
      },
    });
}

  private loadTripDetails(id: number): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.http.get<DriverTripDetailDto>(ApiEndpoints.trips.myById(id)).subscribe({
      next: (data) => {
        this.trip.set(data);
        const list = (data.stops ?? data.tripStops ?? [])
          .slice()
          .sort((a, b) => a.sequence - b.sequence);
        this.stops.set(list);
        this.alerts.set(data.alerts ?? []);
        this.loading.set(false);
        this.initOrUpdateMap();
      },
      error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
        this.loading.set(false);
        this.errorMessage.set(
          err?.error?.detail || err?.error?.title || err?.message || 'Failed to load trip details.'
        );
      },
    });
  }

  private loadRouteHistory(id: number): void {
    this.http.get<RoutePingPoint[]>(ApiEndpoints.tracking.route(id)).subscribe({
      next: (points) => {
        const valid = (points ?? []).filter(
          (p) => Number.isFinite(p.latitude) && Number.isFinite(p.longitude)
        );
        this.routePoints.set(valid);
        this.initOrUpdateMap();
      },
      error: () => {
        this.routePoints.set([]);
        this.initOrUpdateMap();
      },
    });
  }

  private initOrUpdateMap(): void {
    if (!this.viewReady || !this.mapContainer?.nativeElement) return;

    if (!this.map) {
      this.map = L.map(this.mapContainer.nativeElement).setView([31.9539, 35.9106], 8);
      L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors',
      }).addTo(this.map);
      this.routeLayer = L.layerGroup().addTo(this.map);
    }

    this.routeLayer?.clearLayers();
    const bounds: L.LatLngExpression[] = [];

    const pings = this.routePoints();
    if (pings.length > 0) {
      const latLngs: L.LatLngExpression[] = pings.map((p) => [p.latitude, p.longitude]);
      if (latLngs.length > 1) {
        L.polyline(latLngs, { color: '#0ea5e9', weight: 4 }).addTo(this.routeLayer!);
      }
      const last = latLngs[latLngs.length - 1];
      L.circleMarker(last, { radius: 7, color: '#0f172a', fillOpacity: 0.9 })
        .bindPopup('Last recorded ping')
        .addTo(this.routeLayer!);
      bounds.push(...latLngs);
    }

    for (const stop of this.stops()) {
      if (
        typeof stop.latitude === 'number' &&
        typeof stop.longitude === 'number' &&
        Number.isFinite(stop.latitude) &&
        Number.isFinite(stop.longitude)
      ) {
        const point: L.LatLngExpression = [stop.latitude, stop.longitude];
        L.circleMarker(point, {
          radius: 7,
          color: stop.arrivedAt ? '#10b981' : '#f59e0b',
          fillOpacity: 0.9,
        })
          .bindPopup(`Stop #${stop.sequence}: ${stop.zoneName}`)
          .addTo(this.routeLayer!);
        bounds.push(point);
      }
    }

    if (bounds.length > 0) {
      this.map.fitBounds(L.latLngBounds(bounds), { padding: [24, 24] });
    }
    setTimeout(() => this.map?.invalidateSize(), 0);
  }
}