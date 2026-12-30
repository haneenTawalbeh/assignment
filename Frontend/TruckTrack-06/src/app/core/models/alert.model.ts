export type AlertType = 'Speeding' | 'RestrictedZone';
export type AlertStatus = 'Open' | 'Acknowledged' | 'Resolved';

export interface AlertResponseDto {
  id: number;
  tripId: number;
  type: AlertType;
  message: string;
  latitude: number;
  longitude: number;
  status: AlertStatus;
  createdAt: string;
  handledById: number | null;
  handledByName: string | null;
  tripReference: string;
  resolutionNote: string | null;
}

export interface ResolveAlertDto {
  resolutionNote: string;
}


export interface AlertQueryParams {
  tripReference?: string | null;
  type?: AlertType | null;
  status?: AlertStatus | null;
}
