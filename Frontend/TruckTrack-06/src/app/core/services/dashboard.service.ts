import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DashboardDto } from '../models/dashboard.model';

@Service()
export class DashboardService {

  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/Dashboard`;
  private readonly reportsUrl = `${environment.apiUrl}/Reports`;

  getAdminDashboard(): Observable<DashboardDto> {
    return this.http.get<DashboardDto>(`${this.baseUrl}/admin`);
  }

  exportTripsExcel(from: string, to: string): Observable<Blob> {
    return this.http.get(
      `${this.reportsUrl}/trips/excel`,
      {
        params: { from, to },
        responseType: 'blob'
      }
    );
  }

  exportTripsPdf(from: string, to: string): Observable<Blob> {
    return this.http.get(
      `${this.reportsUrl}/trips/pdf`,
      {
        params: { from, to },
        responseType: 'blob'
      }
    );
  }
}
