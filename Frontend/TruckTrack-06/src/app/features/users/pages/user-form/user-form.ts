import { PHONE_PATTERN } from '../../../../core/utils/phone';
import { Component, OnInit, inject, input, output, signal } from '@angular/core';
import { NgTemplateOutlet } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, of, switchMap } from 'rxjs';
import { ToastService } from '../../../../core/services/toast.service';
import { ALL_ROLES, Role } from '../../../../core/models/role.model';
import { UserProfile } from '../../../../core/models/user.model';
import { UserService } from '../../services/user.service';

@Component({
  imports: [ReactiveFormsModule, NgTemplateOutlet],
  selector: 'app-user-form',
  styleUrl: './user-form.css',
  templateUrl: './user-form.html',
})
export class UserForm implements OnInit{
  readonly user = input<UserProfile | null>(null);
  readonly saved = output<void>();
  readonly closed = output<void>();
  readonly inline = input(false);
  readonly prefix = () => (this.inline() ? 'new-' : '');

  private readonly service = inject(UserService);
  private readonly toast = inject(ToastService);

  readonly roles = ALL_ROLES;
  readonly saving = signal(false);

  readonly form = inject(FormBuilder).nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(150)]],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['', [Validators.required, Validators.pattern(PHONE_PATTERN)]],
    role: ['Dispatcher' as Role],
    temporaryPassword: ['', [Validators.required, Validators.minLength(6)]],
    licenceNumber: ['', Validators.maxLength(50)],
    licenceExpiry: [''],
  });

  ngOnInit(): void {
    const u = this.user();
    if (!u) return;
    this.form.patchValue({
      fullName: u.fullName,
      email: u.email,
      phoneNumber: u.phoneNumber,
      role: u.role,
      licenceNumber: u.licenceNumber ?? '',
      licenceExpiry: u.licenceExpiry?.slice(0, 10) ?? '',
    });
    
    this.form.controls.temporaryPassword.disable();
  }

  save(): void {
    if (this.form.invalid) return this.form.markAllAsTouched();
    const v = this.form.getRawValue();
    const driver = v.role === 'Driver';
    if (driver && (!v.licenceNumber.trim() || !v.licenceExpiry)) {
      return this.toast.warning('Licence number and expiry are required for drivers.');
    }
    const profile = {
      fullName: v.fullName.trim(),
      phoneNumber: v.phoneNumber.trim(),
      licenceNumber: driver ? v.licenceNumber.trim() : null,
      
      licenceExpiry: driver ? `${v.licenceExpiry}T00:00:00Z` : null,
    };

    const current = this.user();
    let request: Observable<unknown>;
    if (current) {
      const email = v.email.trim();
      
      const email$: Observable<unknown> = email !== current.email ? this.service.changeEmail(current.id, email) : of(null);
      request = email$.pipe(
        switchMap(() => this.service.updateProfile(current.id, profile)),
        switchMap(() => (v.role !== current.role ? this.service.changeRole(current.id, v.role) : of(null))),
      );
    } else {
      request = this.service.create({ ...profile, email: v.email.trim(), role: v.role, temporaryPassword: v.temporaryPassword });
    }

    this.saving.set(true);
    request.subscribe({
      next: () => {
        this.toast.success(current ? 'User updated.' : 'User created.');
        this.saved.emit();
        
        if (this.inline()) {
          this.form.reset();
          this.saving.set(false);
        }
      },
      error: () => this.saving.set(false),
    });
  }
}
