import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-auth-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  styleUrl: './auth-layout.css',
  templateUrl: './auth-layout.html',
})
export class AuthLayout {
  readonly menuOpen = signal(false);
  readonly loggingOut = signal(false);

  protected readonly authService = inject(AuthService);

  onLogout(): void {
    if (this.loggingOut()) return;

    this.loggingOut.set(true);
    this.menuOpen.set(false);

    try {
      this.authService.logout(true);
    } finally {
      this.loggingOut.set(false);
    }
  }
}