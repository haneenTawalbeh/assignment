import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { PageQuery, PagedResult } from '../../../core/models/pagination.model';
import { ZoneType } from '../../../core/models/enums.model';
import { cleanParams, fetchAll } from '../../../core/utils/http.utils';
import { SaveZoneRequest, Zone } from '../models/zone.model';

@Injectable({ providedIn: 'root' })
export class ZoneService {
  private readonly api = inject(ApiService);

  getZones(query: PageQuery & { type?: ZoneType | ''; customerId?: number | '' }) {
    return this.api.get<PagedResult<Zone>>('zones', { params: cleanParams(query) });
  }
  getAll() {
    return fetchAll((pageNumber) => this.getZones({ pageNumber, pageSize: 50 }));
  }
  create(body: SaveZoneRequest) {
    return this.api.post<Zone>('zones', body);
  }
  update(id: number, body: SaveZoneRequest) {
    return this.api.put<Zone>(`zones/${id}`, body);
  }
  delete(id: number) {
    return this.api.delete<void>(`zones/${id}`);
  }
}
