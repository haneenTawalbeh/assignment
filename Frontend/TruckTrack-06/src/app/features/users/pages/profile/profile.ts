
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, of, switchMap } from 'rxjs';

import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { ToastService } from '../../../../core/services/toast.service';
import { UserProfile } from '../../../../core/models/user.model';
import { UserService } from '../../services/user.service';
import { PHONE_PATTERN } from '../../../../core/utils/phone';
import { fileUrl } from '../../../../core/utils/file-url';

@Component({
  imports: [ReactiveFormsModule, ConfirmDialog],
  selector: 'app-profile',
  styleUrl: './profile.css',
  templateUrl: './profile.html',
})
export class Profile implements OnInit {
  readonly fileUrl = fileUrl;

  private readonly service = inject(UserService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(FormBuilder);

  readonly user = signal<UserProfile | null>(null);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly preview = signal<string | null>(null);
  readonly confirmingDelete = signal(false);

  private selectedPhoto: File | null = null;

  readonly form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(150)]],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['', [Validators.required, Validators.pattern(PHONE_PATTERN)]],
    licenceNumber: ['', Validators.maxLength(50)],
    licenceExpiry: [''],
  });

  readonly passwordForm = this.fb.nonNullable.group({
    currentPassword: ['', Validators.required],
    newPassword: ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', Validators.required],
  });

  blockNonDigits(event: KeyboardEvent): void {
    if (event.ctrlKey || event.metaKey || event.altKey) return;

    const input = event.target as HTMLInputElement;

    if (event.key.length !== 1) return;
    if (/^[0-9]$/.test(event.key)) return;

    if (
      event.key === '+' &&
      input.selectionStart === 0 &&
      (!input.value.includes('+') || input.selectionEnd! > 0)
    ) {
      return;
    }

    event.preventDefault();
  }

  onlyPhoneDigits(input: HTMLInputElement): void {
    const raw = input.value;
    const value =
      (raw.startsWith('+') ? '+' : '') + raw.replace(/[^0-9]/g, '');

    input.value = value;
    this.form.controls.phoneNumber.setValue(value);
  }

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);

    this.service.getMe().subscribe({
      next: (u) => {
        this.apply(u);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }


  selectPhoto(input: HTMLInputElement): void {
    const file = input.files?.[0] ?? null;

    if (file && file.size > 5 * 1024 * 1024) {
      input.value = '';
      this.clearPhoto();
      this.toast.warning('Image must not exceed 5 MB.');
      return;
    }

    this.clearPhoto();

    if (!file) return;

    this.selectedPhoto = file;
    this.preview.set(URL.createObjectURL(file));
  }

  save(input: HTMLInputElement): void {
    const u = this.user();

    if (!u || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const photo = this.selectedPhoto;
    const email = v.email.trim();

    this.saving.set(true);

    const email$: Observable<unknown> =
      email !== u.email
        ? this.service.changeEmail(u.id, email)
        : of(null);

    email$
      .pipe(
        switchMap(() =>
          this.service.updateProfile(u.id, {
            fullName: v.fullName.trim(),
            phoneNumber: v.phoneNumber.trim(),
            licenceNumber:
              u.role === 'Driver' && v.licenceNumber
                ? v.licenceNumber.trim()
                : null,
            licenceExpiry:
              u.role === 'Driver' && v.licenceExpiry
                ? `${v.licenceExpiry}T00:00:00Z`
                : null,
          }),
        ),
        switchMap((updated) =>
          photo ? this.service.uploadPhoto(u.id, photo) : of(updated),
        ),
      )
      .subscribe({
        next: (updated) => {
          this.apply(updated);
          this.clearPhoto();
          input.value = '';
          this.saving.set(false);
          this.toast.success('Profile updated.');
        },
        error: () => {
          this.saving.set(false);
        },
      });
  }

  deletePhoto(): void {
    const u = this.user();

    this.confirmingDelete.set(false);

    if (!u) return;

    this.service.deletePhoto(u.id).subscribe({
      next: (updated) => {
        this.user.set(updated);
        this.toast.success('Photo deleted.');
      },
      error: () => {},
    });
  }

  private clearPhoto(): void {
    const url = this.preview();

    if (url) URL.revokeObjectURL(url);

    this.selectedPhoto = null;
    this.preview.set(null);
  }

  changePassword(): void {
    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }

    const v = this.passwordForm.getRawValue();

    if (v.newPassword !== v.confirmPassword) {
      this.toast.warning('The new passwords do not match.');
      return;
    }

    this.service.changePassword(v.currentPassword, v.newPassword).subscribe({
      next: () => {
        this.passwordForm.reset();
        this.toast.success('Password changed.');
      },
      error: () => {},
    });
  }

  private apply(u: UserProfile): void {
    this.user.set(u);

    this.form.reset({
      fullName: u.fullName,
      email: u.email,
      phoneNumber: u.phoneNumber ?? '',
      licenceNumber: u.licenceNumber ?? '',
      licenceExpiry: u.licenceExpiry?.slice(0, 10) ?? '',
    });
  }
}
