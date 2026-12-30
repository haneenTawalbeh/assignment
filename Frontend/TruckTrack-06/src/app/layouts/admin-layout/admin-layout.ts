import { Component, OnDestroy, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NotificationService } from '../../core/services/notification.service';
import { SignalRService } from '../../core/services/signalr.service';
import { AuthService } from '../../core/services/auth.service';

interface NavItem {
  label: string;
  route: string;
  icon: string;
  exact?: boolean;
}

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './admin-layout.html',
  styles: [
    `
      @media (min-width: 768px) {
        .admin-layout-shell .sidebar {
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
export class AdminLayout implements OnDestroy {
  private readonly notificationService = inject(NotificationService);
  private readonly signalRService = inject(SignalRService);
  private readonly authService = inject(AuthService);

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', route: '/admin/dashboard', icon: 'bi-speedometer', exact: true },
    { label: 'Users & Create Account', route: '/admin/users', icon: 'bi-people' },
    { label: 'Alerts', route: '/admin/alerts', icon: 'bi-exclamation-triangle' },
    { label: 'Audit Log ', route: '/admin/audit-log', icon: 'bi-journal-text' },
    { label: 'Notifications', route: '/admin/notifications', icon: 'bi-bell' },
    { label: 'My Profile', route: '/admin/profile', icon: 'bi-person-circle' },
  ];

  readonly unreadCount = this.notificationService.unreadCount;
  readonly isConnected = this.signalRService.isAnyConnected;

  readonly menuOpen = signal(false);
  readonly loggingOut = signal(false);

  constructor() {
    this.notificationService.loadUnreadCount().subscribe({ error: () => {} });
    void this.signalRService.connectNotifications(() => this.authService.token());
  }

  async logout(): Promise<void> {
    if (this.loggingOut()) return;

    this.loggingOut.set(true);
    this.menuOpen.set(false);

    try {
      await this.signalRService.disconnectAll();
    } catch {
      // تجاهل أي خطأ أثناء إغلاق اتصال SignalR حتى لا يعلّق الخروج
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