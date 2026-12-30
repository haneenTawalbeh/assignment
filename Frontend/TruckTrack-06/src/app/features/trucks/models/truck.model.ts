import { TruckStatus } from '../../../core/models/enums.model';

export interface Truck {
  id: number;
  plateNumber: string;
  model: string;
  capacityTons: number;
  status: TruckStatus;
  photoUrl: string | null;
}

export interface CreateTruckRequest {
  plateNumber: string;
  model: string;
  capacityTons: number;
  photoUrl: string | null;
}

export interface UpdateTruckRequest extends CreateTruckRequest {
  status: TruckStatus;
}
