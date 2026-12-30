import { Zone } from '../../zones/models/zone.model';

export interface Customer {
  id: number;
  name: string;
  phone: string;
  email: string;
  isActive: boolean;
}

export interface CustomerDetails extends Customer {
  zones: Zone[];
}

export interface SaveCustomerRequest {
  name: string;
  phone: string;
  email: string;
}
