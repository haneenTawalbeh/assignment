import { Component, OnDestroy, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { NotificationService } from '../../core/services/notification.service';
import { SignalRService } from '../../core/services/signalr.service';

interface DispatcherNavItem {
  label: string;
  route: string;
  icon: string;
  exact?: boolean;
}

@Component({
  selector: 'app-dispatcher-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './dispatcher-layout.html',
  styleUrl: './dispatcher-layout.css',
  styles: [
    `
      @media (min-width: 768px) {
        .dispatcher-layout-shell .sidebar {
          position: fixed;
          top: 56px;
          bottom: 0;
          left: 0;
          overflow-y: auto;
          z-index: 1020;
        }
      }
    `,
  ],
})
export class DispatcherLayout implements OnDestroy {
  private readonly authService = inject(AuthService);
  private readonly notificationService = inject(NotificationService);
  private readonly signalRService = inject(SignalRService);

  readonly navItems: DispatcherNavItem[] = [
    { label: 'Dashboard & Reports', route: '/dispatcher/dashboard', icon: 'bi-speedometer2', exact: true },
    { label: 'Live Map', route: '/dispatcher/live-map', icon: 'bi-map' },
    { label: 'Trips & Replay', route: '/dispatcher/trips', icon: 'bi-signpost-2' },
    { label: 'Trucks Fleet', route: '/dispatcher/trucks', icon: 'bi-truck' },
    { label: 'Customers', route: '/dispatcher/customers', icon: 'bi-building' },
    { label: 'Zones & Map Picker', route: '/dispatcher/zones', icon: 'bi-bounding-box' },
    { label: 'Alerts', route: '/dispatcher/alerts', icon: 'bi-exclamation-triangle' },
    { label: 'Notifications', route: '/dispatcher/notifications', icon: 'bi-bell' },
    { label: 'My Profile', route: '/dispatcher/profile', icon: 'bi-person-circle' },
  ];

  readonly unreadCount = this.notificationService.unreadCount;
  readonly loggingOut = signal(false);

  constructor() {
    if (this.authService.isAuthenticated()) {
      this.notificationService.loadUnreadCount().subscribe({ error: () => {} });
      void this.signalRService.connectNotifications(() => this.authService.token());
    }
  }

  async logout(): Promise<void> {
    if (this.loggingOut()) return;

    this.loggingOut.set(true);

    try {
      await this.signalRService.disconnectAll();
    } catch {
      // تجاهل أخطاء إغلاق SignalR حتى لا يتعطل الخروج
    } finally {
      this.notificationService.reset();
      this.authService.logout(true);
      this.loggingOut.set(false);
    }
  }

  ngOnDestroy(): void {
    void this.signalRService.disconnectAll();
  }
}