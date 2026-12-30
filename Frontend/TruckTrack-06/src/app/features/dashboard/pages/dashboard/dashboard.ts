import {
  AfterViewInit,
  Component,
  ElementRef,
  inject,
  OnDestroy,
  OnInit,
  PLATFORM_ID,
  signal,
  ViewChild,
} from '@angular/core';
import { DashboardService } from '../../../../core/services/dashboard.service';
import { DashboardDto } from '../../../../core/models/dashboard.model';
import { ToastService } from '../../../../core/services/toast.service';
import ApexCharts from 'apexcharts';
import { isPlatformBrowser } from '@angular/common';
import { RouterLink } from '@angular/router';
import { LoadingSpinner } from '../../../../shared/components/loading-spinner/loading-spinner';

@Component({
  imports: [RouterLink, LoadingSpinner],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit, AfterViewInit, OnDestroy{

  private readonly dashboardService = inject(DashboardService);
  private readonly platformId = inject(PLATFORM_ID);
  private readonly toast = inject(ToastService);

  @ViewChild('deliveriesChart') deliveriesChartEl?: ElementRef<HTMLDivElement>;
  @ViewChild('alertsChart') alertsChartEl?: ElementRef<HTMLDivElement>;


  readonly data = signal<DashboardDto | null>(null);
  readonly loading = signal(true);
  readonly exporting = signal<'excel' | 'pdf' | null>(null);

  private htmlViewReady = false;
  private deliveriesChart?: ApexCharts;
  private alertsChart?: ApexCharts;

  ngOnInit(): void {
    this.dashboardService.getAdminDashboard().subscribe({
      next: (dto) => {
        this.data.set(dto);
        this.loading.set(false);
        console.log(dto);
        if (this.htmlViewReady) {
          void this.renderCharts(dto);
        }
      },
      error: () => {
        this.loading.set(false);
        this.toast.error('Failed to load dashboard metrics.');
      },
    });
  }


  ngAfterViewInit(): void {
    this.htmlViewReady = true;
    const current = this.data();
    if (current) {
      void this.renderCharts(current);
    }
  }


  ngOnDestroy(): void {
    this.deliveriesChart?.destroy();
    this.alertsChart?.destroy();
  }


private getReportDateRange(): { from: string; to: string } {
  const today = new Date();

  const fromDate = new Date(today);
  fromDate.setDate(fromDate.getDate() - 29);

  const formatDate = (date: Date): string => {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  };

  return {
    from: formatDate(fromDate),
    to: formatDate(today)
  };
}

exportExcel(): void {
  if (this.exporting()) return;

  const { from, to } = this.getReportDateRange();

  this.exporting.set('excel');

  this.dashboardService.exportTripsExcel(from, to).subscribe({
    next: (blob) => {
      this.downloadReport(
        blob,
        `trip-report-${from.replace(/-/g, '')}-${to.replace(/-/g, '')}.xlsx`
      );

      this.exporting.set(null);
      this.toast.success('Excel report downloaded successfully.');
    },
    error: () => {
      this.exporting.set(null);
      this.toast.error('Failed to export Excel report.');
    }
  });
}

exportPdf(): void {
  if (this.exporting()) return;

  const { from, to } = this.getReportDateRange();

  this.exporting.set('pdf');

  this.dashboardService.exportTripsPdf(from, to).subscribe({
    next: (blob) => {
      this.downloadReport(
        blob,
        `trip-report-${from.replace(/-/g, '')}-${to.replace(/-/g, '')}.pdf`
      );

      this.exporting.set(null);
      this.toast.success('PDF report downloaded successfully.');
    },
    error: () => {
      this.exporting.set(null);
      this.toast.error('Failed to export PDF report.');
    }
  });
}

private downloadReport(blob: Blob, fileName: string): void {
  const fileUrl = URL.createObjectURL(blob);

  const link = document.createElement('a');
  link.href = fileUrl;
  link.download = fileName;

  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);

  URL.revokeObjectURL(fileUrl);
}



  private async renderCharts(dto: DashboardDto): Promise<void> {
    if (!isPlatformBrowser(this.platformId)) return;
    if (!this.deliveriesChartEl || !this.alertsChartEl) return;
    console.log(dto);

    const deliveries = dto.tripsCompletedPerDay ?? [];
    const alerts = dto.alertsByType ?? [];
    console.log(deliveries);
    console.log(alerts);
    const lineOptions: ApexCharts.ApexOptions = {
  chart: { type: 'line', height: 280, toolbar: { show: false } },
  series: [{ name: 'Completed Trips', data: deliveries.map((d) => d.count ?? 0) }],
  xaxis: {categories: deliveries.map((d) => this.formatDay(String(d.date)))},
  stroke: { curve: 'smooth', width: 2.5 },
  markers: { size: 4 }
};

const barOptions: ApexCharts.ApexOptions = {
  chart: { type: 'bar', height: 280, toolbar: { show: false } },
  series: [{ name: 'Alerts', data: alerts.map((a) => a.count ?? 0) }],
  xaxis: { categories: alerts.map((a) => String(a.alertType ?? 'Unknown')) },
  plotOptions: {bar: { borderRadius: 4, columnWidth: '45%', distributed: true },},
  colors: ['#0ea5e9','#dc2626']};

    if (this.deliveriesChart) {
      await this.deliveriesChart.updateOptions(lineOptions);
    } else {
      this.deliveriesChart = new ApexCharts(this.deliveriesChartEl.nativeElement, lineOptions);
      await this.deliveriesChart.render();
    }

    if (this.alertsChart) {
      await this.alertsChart.updateOptions(barOptions);
    } else {
      this.alertsChart = new ApexCharts(this.alertsChartEl.nativeElement, barOptions);
      await this.alertsChart.render();
    }
  }

  private formatDay(date: string): string {
  return new Date(`${date.slice(0, 10)}T00:00:00`).toLocaleDateString('en-US', {
    month: 'short',
    day: 'numeric',
  }); // "Dec 20"
}


}
