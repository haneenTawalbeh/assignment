import { Component, inject, OnInit, signal } from '@angular/core';
import { AlertService} from '../../../../core/services/alert.service';
import { SignalRService } from '../../../../core/services/signalr.service';
import { AuthService } from '../../../../core/services/auth.service';
import { ToastService } from '../../../../core/services/toast.service';
import { AlertQueryParams, AlertResponseDto, AlertStatus, AlertType } from '../../../../core/models/alert.model';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { LoadingSpinner } from '../../../../shared/components/loading-spinner/loading-spinner';

@Component({
  imports: [DatePipe, FormsModule, RouterLink, LoadingSpinner],
  selector: 'app-alerts-list',
  styleUrl: './alerts-list.css',
  templateUrl: './alerts-list.html',
})

export class AlertsList implements OnInit{
  private readonly alertService = inject(AlertService);
  private readonly signalR = inject(SignalRService);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);

  readonly alerts = signal<AlertResponseDto[]>([]);
  readonly loading = signal(false);
  readonly trackingConnected = this.signalR.trackingConnected;

  // Filters

  tripReferenceFilter = '';
  typeFilter: AlertType | '' = '';
  statusFilter: AlertStatus | '' = '';


  readonly resolvingAlert = signal<AlertResponseDto | null>(null);
  resolutionNote = '';


  ngOnInit(): void {
    this.loadAlerts();
    void this.signalR.connectTracking(
      () => this.auth.token(),
      undefined,
      (payload) => {
        this.toast.warning(`New alert: ${payload.message}`);
        this.loadAlerts();
      }
    );
  }



  loadAlerts():void{
    this.loading.set(true);
    const params:AlertQueryParams={
      tripReference: this.tripReferenceFilter.trim() || null,
      type: this.typeFilter === '' ? null : this.typeFilter,
      status: this.statusFilter === '' ? null : this.statusFilter,
    }

    this.alertService.getAlerts(params).subscribe({
      next:(items)=>{
        this.alerts.set(items);
        this.loading.set(false);
        console.log(items.length);
      },
      error:() => {
        this.loading.set(false);
        this.toast.error('Failed to load alerts.');
      }
    })
  }

  clearFilters(): void {
    this.tripReferenceFilter = '';
    this.typeFilter = '';
    this.statusFilter = '';
    this.loadAlerts();
  }

  acknowledge(alert:AlertResponseDto):void{
    this.alertService.acknowledgeAlert(alert.id).subscribe({
    next: (updated) => {
        this.replaceAlert(updated);
        this.toast.success('Alert acknowledged.');
      },
      error: () => {
        this.toast.error  ('Could not acknowledge alert');
      },
    });
  }

  private replaceAlert(updated: AlertResponseDto): void {
    this.alerts.update((list) =>
      list.map((a) => (a.id === updated.id ? updated : a))
    );
  }


  openResolve(alert: AlertResponseDto): void {
    this.resolvingAlert.set(alert);
    this.resolutionNote = '';
  }

  cancelResolve(): void {
    this.resolvingAlert.set(null);
    this.resolutionNote = '';
  }

  confirmResolve(): void {
    const target = this.resolvingAlert();
    const note = this.resolutionNote.trim();
    if (!target || !note) return;

    this.alertService.resolveAlert(target.id, note).subscribe({
      next: (updated) => {
        this.replaceAlert(updated);
        this.cancelResolve();
        this.toast.success('Alert resolved.');
      },
      error: () => {
        this.toast.error('Could not resolve alert.');
      },
    });
  }


  isOpen(status: AlertStatus): boolean {
  return status === 'Open';
  }

  isAcknowledged(status: AlertStatus): boolean {
    return status === 'Acknowledged';
  }


}

