import { AlertStatus, AlertType, TripStatus, ZoneType } from '../../../core/models/enums.model';

export interface TripListItem {
  id: number;
  reference: string;
  customerName: string;
  truckId: number | null;
  driverId: number | null;
  plannedStart: string;
  expectedArrival: string;
  status: TripStatus;
}

export interface TripStop {
  id: number;
  zoneId: number;
  zoneName: string;
  zoneType: ZoneType;
  latitude: number;
  longitude: number;
  radiusMeters: number;
  sequence: number;
  arrivedAt: string | null;
  receiverName: string | null;
  podPhotoUrl: string | null;
}

export interface TripAlert {
  id: number;
  type: AlertType;
  message: string;
  status: AlertStatus;
  createdAt: string;
  resolutionNote: string | null;
}

export interface TripDetailsModel extends TripListItem {
  customerId: number;
  customerPhone: string;
  customerEmail: string;
  startedAt: string | null;
  deliveredAt: string | null;
  cancelReason: string | null;
  trackingToken: string;
  stops: TripStop[];
  route: { latitude: number; longitude: number; speedKmh: number; recordedAt: string }[];
  alerts: TripAlert[];
}

export interface UpdateTripRequest {
  reference: string;
  customerName: string | null;
  customerPhone: string | null;
  customerEmail: string | null;
  plannedStart: string;
  expectedArrival: string;
  zoneIds: number[];
}

export interface CreateTripRequest extends UpdateTripRequest {
  customerId: number;
}

// ملاحظة: TripQueryDto بيستخدم page مش pageNumber
export interface TripQuery {
  page: number;
  pageSize: number;
  search?: string;
  status?: TripStatus | '';
  startDate?: string;
  endDate?: string;
  sortBy?: 'PlannedStart' | 'ExpectedArrival' | 'Reference' | 'Status';
  sortDescending?: boolean;
}

export const TRIP_BADGES: Record<TripStatus, string> = {
  Planned: 'bg-secondary',
  Dispatched: 'bg-primary',
  InTransit: 'bg-info text-dark',
  Delivered: 'bg-warning text-dark',
  Completed: 'bg-success',
  Cancelled: 'bg-danger',
};
