import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';

interface ValidationErrorBody {
  detail?: string;
  message?: string;
  title?: string;
  errors?: Record<string, string[]>;
}

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [FormsModule, RouterLink],
  styleUrl: './forgot-password.css',
  templateUrl: './forgot-password.html',
})
export class ForgotPassword {
  private readonly authService = inject(AuthService);

  email = '';

  readonly isSubmitting = signal(false);
  readonly emailError = signal<string | null>(null);
  readonly feedbackMessage = signal('');
  readonly feedbackType = signal<'success' | 'danger' | ''>('');

  onSubmit(): void {
    this.emailError.set(null);
    this.feedbackMessage.set('');
    this.feedbackType.set('');

    const normalizedEmail = this.email.trim();
    if (!normalizedEmail) {
      this.emailError.set('Please enter your email address.');
      return;
    }

    if (!EMAIL_REGEX.test(normalizedEmail)) {
      this.emailError.set('Please enter a valid email address.');
      return;
    }

    this.isSubmitting.set(true);

    this.authService
      .forgotPassword({ email: normalizedEmail })
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.feedbackType.set('success');
          this.feedbackMessage.set(
            'If an account with that email exists, a password reset link has been sent.'
          );
        },
        error: (err: unknown) => {
          const httpErr = err instanceof HttpErrorResponse ? err : null;
          const body = (httpErr?.error ?? (err as ValidationErrorBody | null)) as
            | ValidationErrorBody
            | null;

          const firstValidationError = body?.errors
            ? Object.values(body.errors).flat()[0]
            : undefined;

          if (httpErr?.status === 400 && (firstValidationError || body?.detail || body?.message)) {
            this.feedbackType.set('danger');
            this.feedbackMessage.set(
              firstValidationError ?? body?.detail ?? body?.message ?? 'Invalid email address.'
            );
            return;
          }

          // Keep response generic for non-validation / anti-enumeration failures
          this.feedbackType.set('success');
          this.feedbackMessage.set(
            'If an account with that email exists, a password reset link has been sent.'
          );
        },
      });
  }
}