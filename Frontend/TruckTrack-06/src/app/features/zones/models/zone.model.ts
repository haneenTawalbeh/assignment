import { ZoneType } from '../../../core/models/enums.model';

export interface Zone {
  id: number;
  customerId: number | null;
  customerName: string | null;
  name: string;
  type: ZoneType;
  latitude: number;
  longitude: number;
  radiusMeters: number;
}

export type SaveZoneRequest = Omit<Zone, 'id' | 'customerName'>;
