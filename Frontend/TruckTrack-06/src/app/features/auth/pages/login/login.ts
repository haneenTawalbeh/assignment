import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { LoginRequest } from '../../../../core/models/auth.model';

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  email = '';
  password = '';

  readonly submitting = signal(false);
  readonly showPassword = signal(false);
  readonly emailError = signal<string | null>(null);
  readonly passwordError = signal<string | null>(null);
  readonly errorMessage = signal<string | null>(null);

  onSubmit(): void {
    this.emailError.set(null);
    this.passwordError.set(null);
    this.errorMessage.set(null);

    const trimmedEmail = this.email.trim();
    let hasError = false;

    if (!trimmedEmail) {
      this.emailError.set('Email is required.');
      hasError = true;
    } else if (!EMAIL_REGEX.test(trimmedEmail)) {
      this.emailError.set('Please enter a valid email address.');
      hasError = true;
    }

    if (!this.password) {
      this.passwordError.set('Password is required.');
      hasError = true;
    } else if (this.password.length < 8) {
      this.passwordError.set('Password must be at least 8 characters.');
      hasError = true;
    }

    if (hasError) {
      return;
    }

    const payload: LoginRequest = {
      email: trimmedEmail,
      password: this.password,
    };

    this.submitting.set(true);

    this.authService.login(payload).subscribe({
      next: (res) => {
        this.submitting.set(false);

        if (res.mustChangePassword) {
          void this.router.navigate(['/auth/change-password']);
          return;
        }

        void this.router.navigate([this.authService.getHomeRouteForRole(res.role)]);
      },
      error: () => {
        this.submitting.set(false);
        this.errorMessage.set('Invalid email or password');
      },
    });
  }
}