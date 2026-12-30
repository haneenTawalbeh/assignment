export interface LiveTruckUpdateDto {
  tripId: number;
  tripReference: string;
  truckId: number;
  plateNumber: string;
  driverName: string;
  latitude: number;
  longitude: number;
  speedKmh: number;
  hasOpenAlert: boolean;
  lastUpdated: string;
}

export interface LiveAlertPayload {
  id: number;
  tripId: number;
  type: string;
  message: string;
  latitude: number;
  longitude: number;
  status: string;
  createdAt: string;
}
