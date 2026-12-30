import { CommonModule } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ApiEndpoints } from '../../../../core/config/api-endpoints';

export interface DeliveryStopOption {
  id: number;
  tripId: number;
  tripReference: string;
  label: string;
  delivered: boolean;
}

interface DriverTripSummary {
  id: number;
  reference: string;
  status: string;
}

interface PagedTripsResponse {
  items?: DriverTripSummary[];
  Items?: DriverTripSummary[];
}

interface TripStopApiDto {
  id: number;
  zoneName?: string;
  sequence?: number;
  arrivedAt?: string | null;
  receiverName?: string | null;
  podPhotoUrl?: string | null;
}

@Component({
  selector: 'app-proof-of-delivery',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './proof-of-delivery.html',
  styleUrl: './proof-of-delivery.css',
})
export class ProofOfDelivery implements OnInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);

  protected readonly stops = signal<DeliveryStopOption[]>([]);
  protected readonly loadingStops = signal(false);
  protected readonly submitting = signal(false);

  protected selectedStopId: number | null = null;
  protected receiverName = '';

  protected readonly selectedPhotoFile = signal<File | null>(null);
  protected readonly photoPreviewUrl = signal<string | null>(null);
  protected readonly fileError = signal<string | null>(null);
  protected readonly feedbackMessage = signal<string | null>(null);
  protected readonly feedbackType = signal<'success' | 'danger'>('success');

  private readonly allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];
  private readonly maxSizeBytes = 5 * 1024 * 1024; // 5 MB

  ngOnInit(): void {
    this.loadDriverStops();
  }

  ngOnDestroy(): void {
    this.revokePreviewUrl();
  }

  protected loadDriverStops(): void {
    this.loadingStops.set(true);
    this.feedbackMessage.set(null);

    const queryMap = this.route.snapshot.queryParamMap;
    const requestedTripId = Number(queryMap.get('tripId')) || null;
    const requestedStopId = Number(queryMap.get('stopId')) || null;

    const params = new HttpParams().set('page', '1').set('pageSize', '20');

    this.http
      .get<PagedTripsResponse | DriverTripSummary[]>(ApiEndpoints.trips.my, { params })
      .subscribe({
        next: (response) => {
          const trips = Array.isArray(response)
            ? response
            : (response?.items ?? response?.Items ?? []);

          const candidateTrips = requestedTripId
            ? trips.filter((t) => t.id === requestedTripId)
            : trips.filter((t) => t.status === 'InTransit' || t.status === 'Dispatched');

          const targetTrips = candidateTrips.length > 0 ? candidateTrips : trips.slice(0, 3);

          if (targetTrips.length === 0) {
            this.stops.set([]);
            this.loadingStops.set(false);
            return;
          }

          const collected: DeliveryStopOption[] = [];
          let remaining = targetTrips.length;

          for (const trip of targetTrips) {
            this.http
              .get<TripStopApiDto[]>(ApiEndpoints.tripStops.base(trip.id))
              .subscribe({
                next: (tripStops) => {
                  for (const stop of tripStops ?? []) {
                    const delivered = Boolean(stop.podPhotoUrl || stop.receiverName);
                    const seqLabel = stop.sequence ? `Stop ${stop.sequence}` : `Stop #${stop.id}`;
                    const zoneLabel = stop.zoneName ?? 'Delivery Zone';

                    collected.push({
                      id: stop.id,
                      tripId: trip.id,
                      tripReference: trip.reference,
                      label: `${trip.reference} — ${seqLabel} (${zoneLabel})`,
                      delivered,
                    });
                  }
                },
                complete: () => {
                  remaining -= 1;
                  if (remaining === 0) {
                    this.stops.set(collected);
                    this.applyInitialStopSelection(requestedStopId, requestedTripId);
                    this.loadingStops.set(false);
                  }
                },
                error: () => {
                  remaining -= 1;
                  if (remaining === 0) {
                    this.stops.set(collected);
                    this.applyInitialStopSelection(requestedStopId, requestedTripId);
                    this.loadingStops.set(false);
                  }
                },
              });
          }
        },
        error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
          this.loadingStops.set(false);
          this.feedbackType.set('danger');
          this.feedbackMessage.set(
            err?.error?.detail ||
              err?.error?.title ||
              err?.message ||
              'Failed to load delivery stops.'
          );
        },
      });
  }

  protected onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    this.fileError.set(null);

    if (!file) {
      this.selectedPhotoFile.set(null);
      this.revokePreviewUrl();
      return;
    }

    if (!this.allowedTypes.includes(file.type)) {
      this.fileError.set('Please select a JPG, PNG, or WEBP image.');
      input.value = '';
      return;
    }

    if (file.size > this.maxSizeBytes) {
      this.fileError.set('Delivery photo must be 5 MB or smaller.');
      input.value = '';
      return;
    }

    this.revokePreviewUrl();
    this.selectedPhotoFile.set(file);
    this.photoPreviewUrl.set(URL.createObjectURL(file));
  }

  protected onSubmit(): void {
    const stop = this.stops().find((s) => s.id === this.selectedStopId);
    const trimmedReceiver = this.receiverName.trim();
    const file = this.selectedPhotoFile();

    this.feedbackMessage.set(null);

    if (!stop) {
      this.feedbackType.set('danger');
      this.feedbackMessage.set('Please select a delivery stop.');
      return;
    }

    if (!trimmedReceiver) {
      this.feedbackType.set('danger');
      this.feedbackMessage.set('Receiver name is required.');
      return;
    }

    if (!file) {
      this.fileError.set('Delivery photo is required.');
      this.feedbackType.set('danger');
      this.feedbackMessage.set('Please attach a delivery photo.');
      return;
    }

    const formData = new FormData();
    formData.append('ReceiverName', trimmedReceiver);
    formData.append('Photo', file);

    this.submitting.set(true);

    this.http
      .post<TripStopApiDto>(
        ApiEndpoints.tripStops.proofOfDelivery(stop.tripId, stop.id),
        formData
      )
      .subscribe({
        next: () => {
          this.submitting.set(false);
          this.stops.update((list) =>
            list.map((item) =>
              item.id === stop.id ? { ...item, delivered: true } : item
            )
          );
          this.receiverName = '';
          this.selectedPhotoFile.set(null);
          this.revokePreviewUrl();
          this.feedbackType.set('success');
          this.feedbackMessage.set('POD uploaded; stop marked Delivered.');
        },
        error: (err: { message?: string; error?: { detail?: string; title?: string } }) => {
          this.submitting.set(false);
          this.feedbackType.set('danger');
          this.feedbackMessage.set(
            err?.error?.detail ||
              err?.error?.title ||
              err?.message ||
              'Failed to upload Proof of Delivery.'
          );
        },
      });
  }

  private applyInitialStopSelection(
    requestedStopId: number | null,
    requestedTripId: number | null
  ): void {
    const list = this.stops();
    if (list.length === 0) {
      this.selectedStopId = null;
      return;
    }

    if (requestedStopId) {
      const byStop = list.find((s) => s.id === requestedStopId);
      if (byStop) {
        this.selectedStopId = byStop.id;
        return;
      }
    }

    if (requestedTripId) {
      const byTrip = list.find((s) => s.tripId === requestedTripId && !s.delivered);
      if (byTrip) {
        this.selectedStopId = byTrip.id;
        return;
      }
    }

    const firstPending = list.find((s) => !s.delivered);
    this.selectedStopId = (firstPending ?? list[0]).id;
  }

  private revokePreviewUrl(): void {
    const current = this.photoPreviewUrl();
    if (current) {
      URL.revokeObjectURL(current);
      this.photoPreviewUrl.set(null);
    }
  }
}