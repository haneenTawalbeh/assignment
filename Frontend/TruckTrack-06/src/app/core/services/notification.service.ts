
import { HttpClient } from '@angular/common/http';
import { computed, inject, Service, signal } from '@angular/core';
import { environment } from '../../../environments/environment';
import {
  LiveNotificationPayload,
  NotificationItem
} from '../models/notification.model';
import { finalize, tap } from 'rxjs';
import { ToastService } from './toast.service';

@Service()
export class NotificationService {

  private readonly http = inject(HttpClient);
  private readonly toast = inject(ToastService);
  private readonly baseUrl = `${environment.apiUrl}/notifications`;

  private readonly _notifications = signal<NotificationItem[]>([]);
  private readonly _unreadCount = signal(0);
  private readonly _loading = signal(false);

  readonly notifications = this._notifications.asReadonly();
  readonly unreadNotifications = computed(() =>
  this._notifications().filter((n) => !n.isRead)
);

  readonly unreadCount = this._unreadCount.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly hasUnread = computed(() => this._unreadCount() > 0);

 // GET /api/notifications
  loadNotifications() {
    this._loading.set(true);
    return this.http.get<NotificationItem[]>(this.baseUrl).pipe(
      tap((items) => {
        this._notifications.set(items);
        this._unreadCount.set(items.filter((n) => !n.isRead).length);
      }),
      finalize(() => this._loading.set(false))
    );
  }



  // GET /api/notifications/unread-count (navbar bell)
  loadUnreadCount() {
    return this.http
      .get<number>(`${this.baseUrl}/unread-count`)
      .pipe(tap((count) => this._unreadCount.set(count)));
  }

  // PUT /api/notifications/{id}/read
  markAsRead(id: number) {
    return this.http.put<void>(`${this.baseUrl}/${id}/read`, {}).pipe(
      tap(() => {
        const wasUnread = this._notifications().some((n) => n.id === id && !n.isRead);
        this._notifications.update((list) =>
          list.map((n) => (n.id === id ? { ...n, isRead: true } : n))
        );
        if (wasUnread) {
          this._unreadCount.update((c) => Math.max(0, c - 1));
        }
        this.toast.success('Notification marked as read.');
      })
    );
  }

  // PUT /api/notifications/read-all
  markAllAsRead() {
    return this.http.put<void>(`${this.baseUrl}/read-all`, {}).pipe(
      tap(() => {
        this._notifications.update((list) => list.map((n) => ({ ...n, isRead: true })));
        this._unreadCount.set(0);
        this.toast.success('All notifications marked as read.');
      })
    );
  }


  // Called by SignalRService when a live notification arrives
  prependNotification(payload: LiveNotificationPayload) {
    this.toast.warning(payload.message || payload.title, payload.title);

    // Backend only pushes { title, message, link }, so fetch the persisted DTOs (with id, isRead, createdAt)
    this.loadNotifications().subscribe();
  }

  // Call on logout so the next user starts clean
  reset() {
    this._notifications.set([]);
    this._unreadCount.set(0);
  }

}
