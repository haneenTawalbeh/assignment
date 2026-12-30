import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { NotificationService } from '../../core/services/notification.service';
import { SignalRService } from '../../core/services/signalr.service';
import { ToastService } from '../../core/services/toast.service';

interface DriverNavItem {
  label: string;
  route: string;
  icon: string;
  exact?: boolean;
}

@Component({
  selector: 'app-driver-layout',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './driver-layout.html',
  styleUrl: './driver-layout.css',
})
export class DriverLayout implements OnInit, OnDestroy {
  private readonly authService = inject(AuthService);
  private readonly notificationService = inject(NotificationService);
  private readonly signalRService = inject(SignalRService);
  private readonly toastService = inject(ToastService);

  protected readonly menuOpen = signal(false);
  protected readonly loggingOut = signal(false);
  protected readonly unreadCount = this.notificationService.unreadCount;
  protected readonly toasts = this.toastService.toasts;

  protected readonly navItems: DriverNavItem[] = [
    { label: 'My Summary', route: '/driver/dashboard', icon: 'bi-bar-chart', exact: true },
    { label: 'My Trips & GPS', route: '/driver/trips', icon: 'bi-phone' },
    { label: 'Proof of Delivery', route: '/driver/pod', icon: 'bi-camera' },
    { label: 'Notifications', route: '/driver/notifications', icon: 'bi-bell' },
    { label: 'My Profile', route: '/driver/profile', icon: 'bi-person-circle' },
  ];

  ngOnInit(): void {
    if (this.authService.isAuthenticated()) {
      this.notificationService.loadUnreadCount().subscribe({ error: () => {} });
      void this.signalRService.connectNotifications(() => this.authService.token());
    }
  }

  protected dismissToast(id: number): void {
    this.toastService.dismiss(id);
  }

  protected async logout(): Promise<void> {
    if (this.loggingOut()) return;

    this.menuOpen.set(false);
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