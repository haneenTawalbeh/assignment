import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './not-found.html',
  styleUrl: './not-found.css',
})
export class NotFound {
  private readonly authService = inject(AuthService);

  readonly backRoute = computed(() =>
    this.authService.isAuthenticated() ? this.authService.getHomeRouteForRole() : '/'
  );

  readonly backLabel = computed(() =>
    this.authService.isAuthenticated() ? 'Back to Workspace' : 'Back to Home'
  );
}