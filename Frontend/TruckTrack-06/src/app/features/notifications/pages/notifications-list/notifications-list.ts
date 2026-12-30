import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { NotificationService } from '../../../../core/services/notification.service';
import { Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NotificationItem } from '../../../../core/models/notification.model';
import { LoadingSpinner } from '../../../../shared/components/loading-spinner/loading-spinner';
import { DatePipe } from '@angular/common';
import { ToastService } from '../../../../core/services/toast.service';

type FilterMode = 'all' | 'unread';

@Component({
  imports: [DatePipe, LoadingSpinner],
  selector: 'app-notifications-list',
  styleUrl: './notifications-list.css',
  templateUrl: './notifications-list.html',
})
export class NotificationsList implements OnInit{

  private readonly notificationService = inject(NotificationService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly notifications = this.notificationService.notifications;
  readonly unreadCount = this.notificationService.unreadCount;
  readonly loading = this.notificationService.loading;

  readonly filter = signal<FilterMode>('all');
  readonly search = signal('');
  readonly busyId = signal<number | null>(null);
  readonly markingAll = signal(false);

  //filtering and searching
  readonly filteredNotifications=computed(() =>{
    const mode=this.filter();
    const query=this.search().trim().toLowerCase();
    return this.notifications().filter((item)=>{
      if(mode === 'unread' && item.isRead) return false;
      if(!query) return true;
      return (
        item.title.toLowerCase().includes(query) ||
        item.message.toLocaleLowerCase().includes(query)
      );
    });
  });

  ngOnInit(): void {
    this.refresh();
  }

  refresh():void{
    this.search.set('');
    this.filter.set('all');
    this.notificationService.loadNotifications()
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
      error:()=>{
       this.toast.error('Could not load notifications right now.');
      }
    });
  }

  setFilter(mode:FilterMode):void{
    this.filter.set(mode);
  }

  onSearch(value:string):void{
    this.search.set(value);
  }

  markOneRead(item:NotificationItem):void{
    if(item.isRead || this.busyId() === item.id)return;

    this.busyId.set(item.id);
    this.notificationService.markAsRead(item.id)
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
      next: () => this.busyId.set(null),
        error: () => {
          this.busyId.set(null);
          this.toast.error('Failed to mark notification as read.');        },
    });
  }

  markAllRead():void{
    if(this.unreadCount() ===0 || this.markingAll()) return;

    this.markingAll.set(true);
    this.notificationService.markAllAsRead()
    .pipe(takeUntilDestroyed(this.destroyRef))
    .subscribe({
      next:()=>this.markingAll.set(false),
      error: () => {
          this.markingAll.set(false);
          this.toast.error('Failed to mark all notifications as read.');
        },
    });
  }

  async openNotification(item: NotificationItem): Promise<void> {
    if (!item.isRead) {
      this.markOneRead(item);
    }
    if (item.link) {
      await this.router.navigateByUrl(item.link);
    }
  }



}
