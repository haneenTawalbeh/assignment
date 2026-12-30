import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { ChangePasswordRequest } from '../../../../core/models/auth.model';

interface ErrorBody {
  detail?: string;
  message?: string;
  title?: string;
}

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [FormsModule],
  styleUrl: './change-password.css',
  templateUrl: './change-password.html',
})
export class ChangePassword {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  currentPassword = '';
  newPassword = '';
  confirmPassword = '';

  readonly submitting = signal(false);
  readonly feedbackMessage = signal<string | null>(null);
  readonly feedbackType = signal<'success' | 'danger'>('success');

  readonly currentPasswordError = signal<string | null>(null);
  readonly newPasswordError = signal<string | null>(null);
  readonly confirmPasswordError = signal<string | null>(null);

  readonly showCurrentPassword = signal(false);
  readonly showNewPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  onSubmit(): void {
    this.feedbackMessage.set(null);
    this.currentPasswordError.set(null);
    this.newPasswordError.set(null);
    this.confirmPasswordError.set(null);

    let hasError = false;

    if (!this.currentPassword.trim()) {
      this.currentPasswordError.set('Current / temporary password is required.');
      hasError = true;
    }

    if (!this.newPassword) {
      this.newPasswordError.set('New password is required.');
      hasError = true;
    } else if (this.newPassword.length < 8) {
      this.newPasswordError.set('New password must be at least 8 characters.');
      hasError = true;
    }

    if (!this.confirmPassword) {
      this.confirmPasswordError.set('Please confirm your new password.');
      hasError = true;
    } else if (this.newPassword !== this.confirmPassword) {
      this.confirmPasswordError.set('New password and confirmation do not match.');
      hasError = true;
    }

    if (hasError) {
      return;
    }

    const payload: ChangePasswordRequest = {
      currentPassword: this.currentPassword,
      newPassword: this.newPassword,
    };

    this.submitting.set(true);

    this.authService.changePassword(payload).subscribe({
      next: () => {
        this.submitting.set(false);
        this.feedbackType.set('success');
        this.feedbackMessage.set('Password updated successfully. Redirecting...');
        const homeRoute = this.authService.getHomeRouteForRole();
        setTimeout(() => void this.router.navigate([homeRoute]), 900);
      },
      error: (err: unknown) => {
        this.submitting.set(false);
        this.feedbackType.set('danger');

        const httpErr = err instanceof HttpErrorResponse ? err : null;
        const body = (httpErr?.error ?? err) as ErrorBody | null;

        this.feedbackMessage.set(
          body?.detail ??
            body?.message ??
            body?.title ??
            httpErr?.message ??
            'Failed to update password.'
        );
      },
    });
  }
}