import { Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { inject} from '@angular/core';
import { Observable } from 'rxjs';
import { AlertQueryParams, AlertResponseDto, ResolveAlertDto } from '../models/alert.model';
import { environment } from '../../../environments/environment';

@Service()

export class AlertService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}`;

getAlerts(params?: AlertQueryParams): Observable<AlertResponseDto[]> {
  let httpParams = new HttpParams();

  if (params?.tripReference?.trim()) {
    httpParams = httpParams.set('tripReference', params.tripReference.trim());
  }
  if (params?.type) {
    httpParams = httpParams.set('type', params.type);
  }
  if (params?.status) {
    httpParams = httpParams.set('status', params.status);
  }

  return this.http.get<AlertResponseDto[]>(`${this.baseUrl}/alerts`, { params: httpParams });
}

  acknowledgeAlert(id: number): Observable<AlertResponseDto> {
    return this.http.put<AlertResponseDto>(`${this.baseUrl}/alerts/${id}/acknowledge`, {});
  }

  resolveAlert(id: number, resolutionNote: string): Observable<AlertResponseDto> {
    const body: ResolveAlertDto = { resolutionNote: resolutionNote.trim() };
    return this.http.put<AlertResponseDto>(`${this.baseUrl}/alerts/${id}/resolve`, body);
  }

}
