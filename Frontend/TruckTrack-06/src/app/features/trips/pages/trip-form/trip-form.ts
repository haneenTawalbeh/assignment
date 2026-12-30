import { Component, OnInit, computed, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToastService } from '../../../../core/services/toast.service';
import { Customer } from '../../../customers/models/customer.model';
import { CustomerService } from '../../../customers/services/customer.service';
import { Zone } from '../../../zones/models/zone.model';
import { ZoneService } from '../../../zones/services/zone.service';
import { TripDetailsModel } from '../../models/trip.model';
import { TripService } from '../../services/trip.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-trip-form',
  styleUrl: './trip-form.css',
  templateUrl: './trip-form.html',
})
export class TripForm implements OnInit {
  readonly trip = input<TripDetailsModel | null>(null);
  readonly saved = output<void>();
  readonly closed = output<void>();

  private readonly trips = inject(TripService);
  private readonly customerService = inject(CustomerService);
  private readonly zoneService = inject(ZoneService);
  private readonly toast = inject(ToastService);

  readonly customers = signal<Customer[]>([]);
  readonly zones = signal<Zone[]>([]);
  readonly customerId = signal(0);
  readonly stopIds = signal<number[]>([]);
  readonly saving = signal(false);

  // مناطق Delivery لازم تكون لنفس الزبون، والـ Restricted ممنوعة
  readonly allowedZones = computed(() =>
    this.zones().filter((z) => z.type === 'Warehouse' || (z.type === 'Delivery' && z.customerId === this.customerId())),
  );
  readonly stops = computed(() =>
    this.stopIds()
      .map((id) => this.zones().find((z) => z.id === id))
      .filter((z): z is Zone => !!z),
  );

  readonly form = inject(FormBuilder).nonNullable.group({
    reference: ['', [Validators.required, Validators.maxLength(50)]],
    customerName: ['', Validators.maxLength(150)],
    customerPhone: ['', Validators.maxLength(20)],
    customerEmail: ['', Validators.email],
    plannedStart: ['', Validators.required],
    expectedArrival: ['', Validators.required],
  });

  ngOnInit(): void {
    const t = this.trip();
    if (t) {
      this.customerId.set(t.customerId);
      this.stopIds.set(t.stops.map((s) => s.zoneId));
      this.form.patchValue({
        reference: t.reference,
        customerName: t.customerName,
        customerPhone: t.customerPhone,
        customerEmail: t.customerEmail,
        plannedStart: this.toLocalInput(t.plannedStart),
        expectedArrival: this.toLocalInput(t.expectedArrival),
      });
    } else {
      this.customerService.getAll(true).subscribe({ next: (c) => this.customers.set(c), error: () => {} });
    }
    this.zoneService.getAll().subscribe({ next: (z) => this.zones.set(z), error: () => {} });
  }

  selectCustomer(id: number): void {
    this.customerId.set(id);
    // مناطق التوصيل تبعت الزبون القديم ما بتصلح للجديد
    this.stopIds.update((ids) => ids.filter((zoneId) => this.allowedZones().some((z) => z.id === zoneId)));
  }

  addStop(id: number): void {
    if (id && !this.stopIds().includes(id)) this.stopIds.update((ids) => [...ids, id]);
  }

  removeStop(id: number): void {
    this.stopIds.update((ids) => ids.filter((x) => x !== id));
  }

  moveStop(index: number, step: -1 | 1): void {
    const ids = [...this.stopIds()];
    [ids[index], ids[index + step]] = [ids[index + step], ids[index]];
    this.stopIds.set(ids);
  }

  save(): void {
    if (this.form.invalid) return this.form.markAllAsTouched();
    const v = this.form.getRawValue();
    const current = this.trip();
    if (!current && !this.customerId()) return this.toast.warning('Choose a customer.');
    if (new Date(v.expectedArrival) <= new Date(v.plannedStart)) {
      return this.toast.warning('Expected arrival must be after planned start.');
    }
    if (!this.stops().some((z) => z.type === 'Delivery')) return this.toast.warning('Add at least one Delivery stop.');

    const body = {
      reference: v.reference.trim(),
      customerName: v.customerName.trim() || null,
      customerPhone: v.customerPhone.trim() || null,
      customerEmail: v.customerEmail.trim() || null,
      plannedStart: new Date(v.plannedStart).toISOString(),
      expectedArrival: new Date(v.expectedArrival).toISOString(),
      zoneIds: this.stopIds(),
    };
    this.saving.set(true);
    const request = current
      ? this.trips.update(current.id, body)
      : this.trips.create({ ...body, customerId: this.customerId() });
    request.subscribe({
      next: () => {
        this.toast.success(current ? 'Trip updated.' : 'Trip created.');
        this.saved.emit();
      },
      error: () => this.saving.set(false),
    });
  }

  // قيمة input datetime-local لازم تكون بالتوقيت المحلي
  private toLocalInput(iso: string): string {
    const d = new Date(iso);
    return new Date(d.getTime() - d.getTimezoneOffset() * 60000).toISOString().slice(0, 16);
  }
}
