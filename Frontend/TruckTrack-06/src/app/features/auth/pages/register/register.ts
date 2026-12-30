import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';

interface RegisterCustomerRequest {
  fullName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber?: string | null;
}

interface ErrorBody {
  detail?: string;
  message?: string;
  title?: string;
  errors?: Record<string, string[]>;
}

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  styleUrl: './register.css',
  templateUrl: './register.html',
})
export class Register {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  fullName = '';
  email = '';
  phoneNumber = '';
  password = '';
  confirmPassword = '';

  readonly submitting = signal(false);
  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly fullNameError = signal<string | null>(null);
  readonly emailError = signal<string | null>(null);
  readonly phoneError = signal<string | null>(null);
  readonly passwordError = signal<string | null>(null);
  readonly confirmPasswordError = signal<string | null>(null);

  readonly feedbackMessage = signal<string | null>(null);
  readonly feedbackType = signal<'success' | 'danger'>('danger');

  onSubmit(): void {
    this.fullNameError.set(null);
    this.emailError.set(null);
    this.phoneError.set(null);
    this.passwordError.set(null);
    this.confirmPasswordError.set(null);
    this.feedbackMessage.set(null);

    const trimmedName = this.fullName.trim();
    const trimmedEmail = this.email.trim();
    const trimmedPhone = this.phoneNumber.trim();

    let hasError = false;

    if (!trimmedName) {
      this.fullNameError.set('Full name is required.');
      hasError = true;
    } else if (trimmedName.length > 150) {
      this.fullNameError.set('Full name must not exceed 150 characters.');
      hasError = true;
    }

    if (!trimmedEmail) {
      this.emailError.set('Email is required.');
      hasError = true;
    } else if (!EMAIL_REGEX.test(trimmedEmail)) {
      this.emailError.set('Please enter a valid email address.');
      hasError = true;
    }

    if (trimmedPhone.length > 20) {
      this.phoneError.set('Phone number must not exceed 20 characters.');
      hasError = true;
    }

    if (!this.password) {
      this.passwordError.set('Password is required.');
      hasError = true;
    } else if (this.password.length < 8) {
      this.passwordError.set('Password must be at least 8 characters.');
      hasError = true;
    }

    if (!this.confirmPassword) {
      this.confirmPasswordError.set('Please confirm your password.');
      hasError = true;
    } else if (this.password !== this.confirmPassword) {
      this.confirmPasswordError.set('Passwords do not match.');
      hasError = true;
    }

    if (hasError) {
      return;
    }

    const payload: RegisterCustomerRequest = {
      fullName: trimmedName,
      email: trimmedEmail,
      password: this.password,
      confirmPassword: this.confirmPassword,
      phoneNumber: trimmedPhone || null,
    };

    this.submitting.set(true);

    // Assumes AuthService exposes registerCustomer(payload) calling POST /api/auth/register
    this.authService
      .registerCustomer(payload)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: () => {
          this.feedbackType.set('success');
          this.feedbackMessage.set('Account created successfully. Redirecting to sign in...');
          setTimeout(() => {
            void this.router.navigate(['/auth/login'], {
              queryParams: { registered: '1' },
            });
          }, 900);
        },
        error: (err: unknown) => {
          this.feedbackType.set('danger');
          const httpErr = err instanceof HttpErrorResponse ? err : null;
          const body = (httpErr?.error ?? err) as ErrorBody | null;

          const firstValidationError = body?.errors
            ? Object.values(body.errors).flat()[0]
            : undefined;

          const message =
            firstValidationError ??
            body?.detail ??
            body?.message ??
            body?.title ??
            'Registration failed. Please check your details.';

          if (httpErr?.status === 409 || message.toLowerCase().includes('already registered')) {
            this.emailError.set(message);
          }

          this.feedbackMessage.set(message);
        },
      });
  }
}