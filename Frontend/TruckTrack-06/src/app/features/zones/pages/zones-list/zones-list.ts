import { Component, OnInit, inject, signal } from '@angular/core';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { Pager } from '../../../../shared/components/pager/pager';
import { ToastService } from '../../../../core/services/toast.service';
import { PagedResult } from '../../../../core/models/pagination.model';
import { ZONE_TYPES, ZoneType } from '../../../../core/models/enums.model';
import { Customer } from '../../../customers/models/customer.model';
import { CustomerService } from '../../../customers/services/customer.service';
import { Zone } from '../../models/zone.model';
import { ZoneService } from '../../services/zone.service';
import { ZoneForm } from '../zone-form/zone-form';

@Component({
  imports: [ConfirmDialog, Pager, ZoneForm],
  selector: 'app-zones-list',
  styleUrl: './zones-list.css',
  templateUrl: './zones-list.html',
})
export class ZonesList implements OnInit {
  private readonly service = inject(ZoneService);
  private readonly customerService = inject(CustomerService);
  private readonly toast = inject(ToastService);

  readonly types = ZONE_TYPES;
  readonly result = signal<PagedResult<Zone> | null>(null);
  readonly allZones = signal<Zone[]>([]); // للخريطة (بدون pagination)
  readonly customers = signal<Customer[]>([]);
  readonly loading = signal(true);
  readonly editing = signal<Zone | null>(null);
  readonly toDelete = signal<Zone | null>(null);

  query = { pageNumber: 1, pageSize: 10, search: '', type: '' as ZoneType | '', customerId: '' as number | '', sortBy: 'name', sortDescending: false };

  ngOnInit(): void {
    this.customerService.getAll().subscribe({ next: (c) => this.customers.set(c), error: () => {} });
    this.loadMapZones();
    this.load();
  }

  loadMapZones(): void {
    this.service.getAll().subscribe({ next: (z) => this.allZones.set(z), error: () => {} });
  }

  load(): void {
    this.loading.set(true);
    this.service.getZones(this.query).subscribe({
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

  filter(patch: Partial<typeof this.query>): void {
    this.query = { ...this.query, ...patch, pageNumber: 1 };
    this.load();
  }

  goTo(pageNumber: number): void {
    this.query = { ...this.query, pageNumber };
    this.load();
  }

  onSaved(): void {
    this.editing.set(null);
    this.loadMapZones();
    this.load();
  }

  confirmDelete(): void {
    const zone = this.toDelete();
    if (!zone) return;
    this.toDelete.set(null);
    this.service.delete(zone.id).subscribe({
      next: () => {
        this.toast.success('Zone deleted.');
        if (this.editing()?.id === zone.id) this.editing.set(null);
        this.loadMapZones();
        this.load();
      },
      error: () => {},
    });
  }
}
