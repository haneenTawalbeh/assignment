import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { PageHeader } from '../../../../shared/components/page-header/page-header';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { Pager } from '../../../../shared/components/pager/pager';
import { ToastService } from '../../../../core/services/toast.service';
import { PagedResult } from '../../../../core/models/pagination.model';
import { Customer, CustomerDetails } from '../../models/customer.model';
import { CustomerService } from '../../services/customer.service';

@Component({
  imports: [ReactiveFormsModule, PageHeader, ConfirmDialog, Pager],
  selector: 'app-customers-list',
  styleUrl: './customers-list.css',
  templateUrl: './customers-list.html',
})
export class CustomersList implements OnInit{
  private readonly service = inject(CustomerService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(FormBuilder);

  readonly result = signal<PagedResult<Customer> | null>(null);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly formOpen = signal(false);
  readonly editing = signal<Customer | null>(null);
  readonly details = signal<CustomerDetails | null>(null);
  readonly pending = signal<{ action: 'delete' | 'deactivate'; customer: Customer } | null>(null);

  query = { pageNumber: 1, pageSize: 10, search: '', isActive: '' as boolean | '', sortBy: 'name', sortDescending: false };

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    phone: ['', [Validators.required, Validators.maxLength(20)]],
    email: ['', [Validators.required, Validators.email]],
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.service.getCustomers(this.query).subscribe({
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

  filterActive(value: string): void {
    this.filter({ isActive: value === '' ? '' : value === 'true' });
  }

  goTo(pageNumber: number): void {
    this.query = { ...this.query, pageNumber };
    this.load();
  }

  openForm(customer: Customer | null = null): void {
    this.editing.set(customer);
    this.form.reset({ name: customer?.name ?? '', phone: customer?.phone ?? '', email: customer?.email ?? '' });
    this.formOpen.set(true);
  }

  view(customer: Customer): void {
    this.service.getById(customer.id).subscribe({ next: (d) => this.details.set(d), error: () => {} });
  }

  save(): void {
    if (this.form.invalid) return this.form.markAllAsTouched();
    const body = this.form.getRawValue();
    const current = this.editing();
    this.saving.set(true);
    (current ? this.service.update(current.id, body) : this.service.create(body)).subscribe({
      next: () => {
        this.saving.set(false);
        this.formOpen.set(false);
        this.toast.success(current ? 'Customer updated.' : 'Customer added.');
        this.load();
      },
      error: () => this.saving.set(false),
    });
  }

  confirmPending(): void {
    const p = this.pending();
    if (!p) return;
    this.pending.set(null);
    const done = {
      next: () => {
        this.toast.success(p.action === 'delete' ? 'Customer deleted.' : 'Customer deactivated.');
        this.load();
      },
      error: () => {},
    };
    if (p.action === 'delete') this.service.delete(p.customer.id).subscribe(done);
    else this.service.deactivate(p.customer.id).subscribe(done);
  }
}
