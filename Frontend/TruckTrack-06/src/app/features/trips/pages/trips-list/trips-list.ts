import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { PageHeader } from '../../../../shared/components/page-header/page-header';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { Pager } from '../../../../shared/components/pager/pager';
import { ToastService } from '../../../../core/services/toast.service';
import { PagedResult } from '../../../../core/models/pagination.model';
import { TRIP_STATUSES } from '../../../../core/models/enums.model';
import { UserProfile } from '../../../../core/models/user.model';
import { Truck } from '../../../trucks/models/truck.model';
import { TruckService } from '../../../trucks/services/truck.service';
import { UserService } from '../../../users/services/user.service';
import { TRIP_BADGES, TripDetailsModel, TripListItem, TripQuery } from '../../models/trip.model';
import { TripService } from '../../services/trip.service';
import { TripForm } from '../trip-form/trip-form';
import { TripDetails } from '../trip-details/trip-details';

@Component({
  imports: [DatePipe, PageHeader, ConfirmDialog, Pager, TripForm, TripDetails],
  selector: 'app-trips-list',
  styleUrl: './trips-list.css',
  templateUrl: './trips-list.html',
})
export class TripsList implements OnInit{
  private readonly service = inject(TripService);
  private readonly truckService = inject(TruckService);
  private readonly userService = inject(UserService);
  private readonly toast = inject(ToastService);

  readonly statuses = TRIP_STATUSES;
  readonly badges = TRIP_BADGES;
  readonly result = signal<PagedResult<TripListItem> | null>(null);
  readonly loading = signal(true);
  readonly busy = signal(false);

  readonly trucks = signal<Truck[]>([]);
  readonly drivers = signal<UserProfile[] | null>(null);
  readonly driversLoadFailed = signal(false);
  readonly availableTrucks = signal<Truck[]>([]);

  readonly formOpen = signal(false);
  readonly editing = signal<TripDetailsModel | null>(null);
  readonly details = signal<TripDetailsModel | null>(null);
  readonly assigning = signal<TripListItem | null>(null);
  readonly cancelling = signal<TripListItem | null>(null);
  readonly confirming = signal<{ action: 'dispatch' | 'complete'; trip: TripListItem } | null>(null);

  query: TripQuery = { page: 1, pageSize: 10, search: '', status: '', startDate: '', endDate: '', sortBy: 'PlannedStart', sortDescending: true };

  ngOnInit(): void {
  this.truckService.getAll().subscribe({
    next: (t) => this.trucks.set(t),
    error: () => {},
  });

  this.userService.getDrivers().subscribe({
    next: (drivers) => {
      this.drivers.set(drivers);
    },
    error: () => {
      this.driversLoadFailed.set(true);
    },
  });

  // Load trips
  this.load();
}

  load(): void {
    this.loading.set(true);
    this.service.getTrips(this.query).subscribe({
      next: (r) => {
        if (!r.items.length && r.pageNumber > 1) return this.goTo(r.pageNumber - 1);
        this.result.set(r);
        this.loading.set(false);
      },
      error: () => {
        this.result.set(null);
        this.loading.set(false);
      },
    });
  }

  filter(patch: Partial<TripQuery>): void {
    this.query = { ...this.query, ...patch, page: 1 };
    this.load();
  }

  goTo(page: number): void {
    this.query = { ...this.query, page };
    this.load();
  }

  truckLabel(id: number | null): string {
    if (id === null) return '—';
    return this.trucks().find((t) => t.id === id)?.plateNumber ?? `#${id}`;
  }

  driverLabel(id: number | null): string {
    if (id === null) return '—';
    return this.drivers()?.find((d) => d.id === id)?.fullName ?? `#${id}`;
  }

  openCreate(): void {
    this.editing.set(null);
    this.formOpen.set(true);
  }

  openEdit(trip: TripListItem): void {
    this.service.getById(trip.id).subscribe({
      next: (d) => {
        this.editing.set(d);
        this.formOpen.set(true);
      },
      error: () => {},
    });
  }

  view(trip: TripListItem): void {
    this.service.getById(trip.id).subscribe({ next: (d) => this.details.set(d), error: () => {} });
  }

  openAssign(trip: TripListItem): void {
    this.availableTrucks.set([]);
    this.assigning.set(trip);
    this.truckService.getAvailable().subscribe({ next: (t) => this.availableTrucks.set(t), error: () => {} });
  }

  assign(truckId: string, driverId: string): void {
    const trip = this.assigning();
    if (!trip) return;
    if (!+truckId || !+driverId) return this.toast.warning('Choose a truck and a driver.');
    this.run(this.service.assign(trip.id, +truckId, +driverId), 'Truck and driver assigned.', () => this.assigning.set(null));
  }

  cancelTrip(reason: string): void {
    const trip = this.cancelling();
    if (!trip) return;
    if (!reason.trim()) return this.toast.warning('Cancel reason is required.');
    this.run(this.service.cancel(trip.id, reason.trim()), 'Trip cancelled.', () => this.cancelling.set(null));
  }

  confirmAction(): void {
    const c = this.confirming();
    if (!c) return;
    this.confirming.set(null);
    if (c.action === 'dispatch') this.run(this.service.dispatch(c.trip.id), 'Trip dispatched.');
    else this.run(this.service.complete(c.trip.id), 'Trip completed.');
  }

  onSaved(): void {
    this.formOpen.set(false);
    this.load();
  }

  private run(request: Observable<unknown>, message: string, done?: () => void): void {
    this.busy.set(true);
    request.subscribe({
      next: () => {
        this.busy.set(false);
        done?.();
        this.toast.success(message);
        this.load();
      },
      error: () => this.busy.set(false), // الـ errorInterceptor بيعرض رسالة الخطأ
    });
  }
}
