export type TripStatus = 'Planned' | 'Dispatched' | 'InTransit' | 'Delivered' | 'Completed' | 'Cancelled';
export type TruckStatus = 'Available' | 'OnTrip' | 'Maintenance';
export type ZoneType = 'Delivery' | 'Warehouse' | 'Restricted';
export type AlertType = 'Speeding' | 'RestrictedZone';
export type AlertStatus = 'Open' | 'Acknowledged' | 'Resolved';

export const TRIP_STATUSES: readonly TripStatus[] = [
  'Planned', 'Dispatched', 'InTransit', 'Delivered', 'Completed', 'Cancelled'
];

export const TRUCK_STATUSES: readonly TruckStatus[] = [
  'Available', 'OnTrip', 'Maintenance'
];

export const ZONE_TYPES: readonly ZoneType[] = [
  'Delivery', 'Warehouse', 'Restricted'
];

export const ALERT_TYPES: readonly AlertType[] = [
  'Speeding', 'RestrictedZone'
];

export const ALERT_STATUSES: readonly AlertStatus[] = [
  'Open', 'Acknowledged', 'Resolved'
];