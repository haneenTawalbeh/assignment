import { fileUrl } from '../../../../core/utils/file-url';
import { Component, OnInit, inject, signal } from '@angular/core';
import { of } from 'rxjs';
import { switchMap, finalize } from 'rxjs/operators';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { PageHeader } from '../../../../shared/components/page-header/page-header';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { Pager } from '../../../../shared/components/pager/pager';
import { ToastService } from '../../../../core/services/toast.service';
import { PagedResult } from '../../../../core/models/pagination.model';
import { TRUCK_STATUSES, TruckStatus } from '../../../../core/models/enums.model';
import { Truck } from '../../models/truck.model';
import { TruckService } from '../../services/truck.service';

@Component({
  imports: [ReactiveFormsModule, PageHeader, ConfirmDialog, Pager],
  selector: 'app-trucks-list',
  styleUrl: './trucks-list.css',
  templateUrl: './trucks-list.html',
})
export class TrucksList implements OnInit {
  readonly fileUrl = fileUrl;

  private readonly service = inject(TruckService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(FormBuilder);

  readonly statuses = TRUCK_STATUSES;
  readonly result = signal<PagedResult<Truck> | null>(null);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly formOpen = signal(false);
  readonly editing = signal<Truck | null>(null);
  readonly toDelete = signal<Truck | null>(null);

  readonly preview = signal<string | null>(null);
  private selectedPhoto: File | null = null;
  readonly removePhoto = signal(false);

  query = {
    pageNumber: 1,
    pageSize: 10,
    search: '',
    status: '' as TruckStatus | '',
    sortBy: 'plateNumber',
    sortDescending: false,
  };

  readonly form = this.fb.nonNullable.group({
    plateNumber: ['', [Validators.required, Validators.maxLength(20)]],
    model: ['', [Validators.required, Validators.maxLength(100)]],
    capacityTons: [1, [Validators.required, Validators.min(0.01)]],
    status: ['Available' as TruckStatus],
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);

    this.service.getTrucks(this.query).subscribe({
      next: (r) => {
        if (!r.items.length && r.pageNumber > 1) {
          return this.goTo(r.pageNumber - 1);
        }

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

  openForm(truck: Truck | null = null): void {
    this.clearPhoto();

    this.editing.set(truck);

    this.form.reset({
      plateNumber: truck?.plateNumber ?? '',
      model: truck?.model ?? '',
      capacityTons: truck?.capacityTons ?? 1,
      status: truck?.status ?? 'Available',
    });

    this.formOpen.set(true);
  }

  selectPhoto(input: HTMLInputElement): void {
    const file = input.files?.[0];

    if (!file) return;

    const allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];

    if (!allowedTypes.includes(file.type)) {
      this.toast.error('Please choose a JPG, PNG, or WEBP image.');
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.toast.error('Photo size must not exceed 5 MB.');
      input.value = '';
      return;
    }

    this.clearPhoto();

    this.selectedPhoto = file;
    this.preview.set(URL.createObjectURL(file));
  }

  private clearPhoto(): void {
    const currentPreview = this.preview();

    if (currentPreview) {
      URL.revokeObjectURL(currentPreview);
    }

    this.preview.set(null);
    this.selectedPhoto = null;
    this.removePhoto.set(false);
  }

  deletePhoto(input: HTMLInputElement): void {
  if (this.preview()) {
    this.clearPhoto();
  } else {
    this.removePhoto.set(true);
  }
  input.value = '';
  }

  closeForm(): void {
    this.clearPhoto();
    this.formOpen.set(false);
    this.editing.set(null);
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const current = this.editing();
    const photo = this.selectedPhoto;
    const shouldRemove = this.removePhoto();

    this.saving.set(true);

    const request = current
      ? this.service.update(current.id, {
          plateNumber: v.plateNumber,
          model: v.model,
          capacityTons: v.capacityTons,
          status: v.status,
          photoUrl: null,
        })
      : this.service.create({
          plateNumber: v.plateNumber,
          model: v.model,
          capacityTons: v.capacityTons,
          photoUrl: null,
        });

    request.pipe(
      switchMap((truck) => {
        if (photo) return this.service.uploadPhoto(truck.id, photo);
        if (shouldRemove) return this.service.deletePhoto(truck.id);
        return of(truck);
      }),
      finalize(() => this.saving.set(false))
    ).subscribe({
      next: () => {
        this.closeForm();
        this.toast.success(current ? 'Truck updated.' : 'Truck added.');
        this.load();
      },
      error: () => {},
    });
  }

  toggle(truck: Truck): void {
    this.service.toggleStatus(truck.id).subscribe({
      next: (t) => {
        this.toast.success(`${t.plateNumber} is now ${t.status}.`);
        this.load();
      },
      error: () => {},
    });
  }

  confirmDelete(): void {
    const truck = this.toDelete();

    if (!truck) return;

    this.toDelete.set(null);

    this.service.delete(truck.id).subscribe({
      next: () => {
        this.toast.success('Truck deleted.');
        this.load();
      },
      error: () => {},
    });
  }
}
