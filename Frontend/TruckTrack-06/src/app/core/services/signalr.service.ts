import { computed, inject, Injectable, signal, PLATFORM_ID } from '@angular/core';
import { environment } from '../../../environments/environment';
import { NotificationService } from './notification.service';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { LiveNotificationPayload } from '../models/notification.model';
import { LiveAlertPayload, LiveTruckUpdateDto } from '../models/tracking.model';
import { isPlatformBrowser } from '@angular/common';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private readonly notificationService = inject(NotificationService);
  private readonly platformId = inject(PLATFORM_ID);

  private notificationsConn?: HubConnection;
  private trackingConn?: HubConnection;

  private readonly _notificationsConnected = signal(false);
  private readonly _trackingConnected = signal(false);
  readonly notificationsConnected = this._notificationsConnected.asReadonly();
  readonly trackingConnected = this._trackingConnected.asReadonly();
  readonly isAnyConnected = computed(
    () => this._notificationsConnected() || this._trackingConnected()
  );

  private buildHubUrl(hubPath: string): string {
    return `${environment.hubsUrl}${hubPath}`;
  }

  async connectNotifications(tokenFactory: () => string | null): Promise<void> {
    if (!isPlatformBrowser(this.platformId)) return;

    if (
      this.notificationsConn &&
      this.notificationsConn.state !== HubConnectionState.Disconnected
    ) {
      return;
    }

    const connection = new HubConnectionBuilder()
      .withUrl(this.buildHubUrl('/notifications'), {
        accessTokenFactory: () => tokenFactory() ?? '',
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on('ReceiveNotification', (payload: LiveNotificationPayload) => {
      this.notificationService.prependNotification(payload);
    });

    connection.onreconnecting(() => {
      this._notificationsConnected.set(false);
    });

    connection.onreconnected(() => {
      this._notificationsConnected.set(true);
      this.notificationService.loadNotifications().subscribe();
    });

    connection.onclose(() => {
      this._notificationsConnected.set(false);
    });

    this.notificationsConn = connection;

    try {
      await connection.start();
      this._notificationsConnected.set(true);
    } catch (err) {
      this._notificationsConnected.set(false);
      console.error('Failed to connect to notifications hub:', err);
    }
  }

  async connectTracking(
    tokenFactory: () => string | null,
    onLocationUpdated?: (update: LiveTruckUpdateDto) => void,
    onAlertCreated?: (alert: LiveAlertPayload) => void
  ): Promise<HubConnection | null> {
    if (!isPlatformBrowser(this.platformId)) return null;

    if (this.trackingConn && this.trackingConn.state !== HubConnectionState.Disconnected) {
      return this.trackingConn;
    }

    const connection = new HubConnectionBuilder()
      .withUrl(this.buildHubUrl('/tracking'), {
        accessTokenFactory: () => tokenFactory() ?? '',
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on('LocationUpdated', (update: LiveTruckUpdateDto) => {
      onLocationUpdated?.(update);
    });

    connection.on('AlertCreated', (alert: LiveAlertPayload) => {
      onAlertCreated?.(alert);
    });

    connection.onreconnecting(() => {
      this._trackingConnected.set(false);
    });

    connection.onreconnected(() => {
      this._trackingConnected.set(true);
    });

    connection.onclose(() => {
      this._trackingConnected.set(false);
    });

    this.trackingConn = connection;

    try {
      await connection.start();
      this._trackingConnected.set(true);
      return connection;
    } catch (err) {
      this._trackingConnected.set(false);
      console.error('Failed to connect to tracking hub:', err);
      return null;
    }
  }

  async disconnectTracking(): Promise<void> {
    if (this.trackingConn) {
      await this.trackingConn.stop();
      this.trackingConn = undefined;
    }
    this._trackingConnected.set(false);
  }

  async disconnectNotifications(): Promise<void> {
    if (this.notificationsConn) {
      await this.notificationsConn.stop();
      this.notificationsConn = undefined;
    }
    this._notificationsConnected.set(false);
  }

  async disconnectAll(): Promise<void> {
    await Promise.all([
      this.disconnectTracking(),
      this.disconnectNotifications(),
    ]);
  }
}