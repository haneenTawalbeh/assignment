// src/app/core/models/dashboard.model.ts
export interface DashboardKpiDto {
  trucksOnTheRoad: number;
  tripsToday: number;
  onTimeRate: number;
  openAlerts: number;
}

export interface DailyCountDto {
  date: string;
  count: number;
}

export interface AlertTypeCountDto {
  alertType: string;
  count: number;
}

export interface DashboardDto {
  kpis: DashboardKpiDto;
  tripsCompletedPerDay: DailyCountDto[];
  alertsByType: AlertTypeCountDto[];
}
