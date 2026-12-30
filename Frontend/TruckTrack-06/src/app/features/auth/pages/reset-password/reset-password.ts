import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';

interface ErrorBody {
  detail?: string;
  message?: string;
  title?: string;
}

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [FormsModule, RouterLink],
  styleUrl: './reset-password.css',
  templateUrl: './reset-password.html',
})
export class ResetPassword implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);

  email = '';
  token = '';
  newPassword = '';
  confirmPassword = '';

  readonly isSubmitting = signal(false);
  readonly showNewPassword = signal(false);
  readonly showConfirmPassword = signal(false);
  readonly newPasswordError = signal<string | null>(null);
  readonly confirmPasswordError = signal<string | null>(null);
  readonly feedbackMessage = signal('');
  readonly feedbackType = signal<'success' | 'danger' | ''>('');

  ngOnInit(): void {
    const query = this.route.snapshot.queryParamMap;
    this.email = (query.get('email') ?? '').trim();
    this.token = (query.get('token') ?? '').trim();

    if (!this.email || !this.token) {
      this.feedbackType.set('danger');
      this.feedbackMessage.set(
        'Invalid or incomplete reset link. Please request a new password reset email.'
      );
    }
  }

  onSubmit(): void {
    this.newPasswordError.set(null);
    this.confirmPasswordError.set(null);
    this.feedbackMessage.set('');
    this.feedbackType.set('');

    if (!this.email || !this.token) {
      this.feedbackType.set('danger');
      this.feedbackMessage.set('Invalid or expired password reset link.');
      return;
    }

    let hasError = false;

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

    this.isSubmitting.set(true);

    this.authService
      .resetPassword({
        email: this.email,
        token: this.token,
        newPassword: this.newPassword,
      })
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.feedbackType.set('success');
          this.feedbackMessage.set(
            'Password has been reset successfully. Redirecting to sign in...'
          );
          this.newPassword = '';
          this.confirmPassword = '';

          setTimeout(() => {
            void this.router.navigate(['/auth/login']);
          }, 1200);
        },
        error: (err: unknown) => {
          this.feedbackType.set('danger');
          const httpErr = err instanceof HttpErrorResponse ? err : null;
          const body = (httpErr?.error ?? err) as ErrorBody | null;

          this.feedbackMessage.set(
            body?.detail ??
              body?.message ??
              body?.title ??
              'Invalid or expired password reset token.'
          );
        },
      });
  }
}