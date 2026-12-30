import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { PagedResult } from '../../../core/models/pagination.model';
import { cleanParams } from '../../../core/utils/http.utils';
import { CreateTripRequest, TripDetailsModel, TripListItem, TripQuery, UpdateTripRequest } from '../models/trip.model';

@Injectable({ providedIn: 'root' })
export class TripService {
  private readonly api = inject(ApiService);

  getTrips(query: TripQuery) {
    return this.api.get<PagedResult<TripListItem>>('trips', { params: cleanParams(query) });
  }
  getById(id: number) {
    return this.api.get<TripDetailsModel>(`trips/${id}`);
  }
  create(body: CreateTripRequest) {
    return this.api.post<TripDetailsModel>('trips', body);
  }
  update(id: number, body: UpdateTripRequest) {
    return this.api.put<TripDetailsModel>(`trips/${id}`, body);
  }
  assign(id: number, truckId: number, driverId: number) {
    return this.api.post<TripDetailsModel>(`trips/${id}/assign`, { truckId, driverId });
  }
  dispatch(id: number) {
    return this.api.post<TripDetailsModel>(`trips/${id}/dispatch`, {});
  }
  complete(id: number) {
    return this.api.post<TripDetailsModel>(`trips/${id}/complete`, {});
  }
  cancel(id: number, cancelReason: string) {
    return this.api.post<TripDetailsModel>(`trips/${id}/cancel`, { cancelReason });
  }
}
