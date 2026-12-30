import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { PageQuery, PagedResult } from '../../../core/models/pagination.model';
import { TruckStatus } from '../../../core/models/enums.model';
import { cleanParams, fetchAll } from '../../../core/utils/http.utils';
import { CreateTruckRequest, Truck, UpdateTruckRequest } from '../models/truck.model';

@Injectable({ providedIn: 'root' })
export class TruckService {
  private readonly api = inject(ApiService);

  getTrucks(query: PageQuery & { status?: TruckStatus | '' }) {
    return this.api.get<PagedResult<Truck>>('trucks', { params: cleanParams(query) });
  }
  getAll() {
    return fetchAll((pageNumber) => this.getTrucks({ pageNumber, pageSize: 50 }));
  }
  getAvailable() {
    return this.api.get<Truck[]>('trucks/available');
  }
  create(body: CreateTruckRequest) {
    return this.api.post<Truck>('trucks', body);
  }
  update(id: number, body: UpdateTruckRequest) {
    return this.api.put<Truck>(`trucks/${id}`, body);
  }
  uploadPhoto(id: number, file: File) {
  const form = new FormData();
  form.append('File', file);

  return this.api.patch<Truck>(`trucks/${id}/photo`, form);
  }
  deletePhoto(id: number) {
  return this.api.delete<Truck>(`trucks/${id}/photo`);
 }
  delete(id: number) {
    return this.api.delete<void>(`trucks/${id}`);
  }
  toggleStatus(id: number) {
    return this.api.patch<Truck>(`trucks/${id}/toggle-status`);
  }
}
