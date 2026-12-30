import { Component, OnInit, inject, signal } from '@angular/core';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { Pager } from '../../../../shared/components/pager/pager';
import { ToastService } from '../../../../core/services/toast.service';
import { PagedResult } from '../../../../core/models/pagination.model';
import { UserProfile } from '../../../../core/models/user.model';
import { UserService } from '../../services/user.service';
import { UserForm } from '../user-form/user-form';

@Component({
  imports: [ConfirmDialog, Pager, UserForm],
  selector: 'app-users-list',
  styleUrl: './users-list.css',
  templateUrl: './users-list.html',
})
export class UsersList implements OnInit{
  private readonly service = inject(UserService);
  private readonly toast = inject(ToastService);

  readonly result = signal<PagedResult<UserProfile> | null>(null);
  readonly loading = signal(true);
  readonly myId = signal<number | null>(null);
  readonly formOpen = signal(false);
  readonly editing = signal<UserProfile | null>(null);
  readonly toToggle = signal<UserProfile | null>(null);

  query = { pageNumber: 1, pageSize: 10, search: '', sortBy: 'fullName', sortDescending: false };

  ngOnInit(): void {
    this.service.getMe().subscribe({ next: (me) => this.myId.set(me.id), error: () => {} });
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.service.getUsers(this.query).subscribe({
      next: (r) => {
        this.result.set(r);
        this.loading.set(false);
      },
      error: () => {
        this.result.set(null);
        this.loading.set(false);
      },
    });
  }

  filter(patch: Partial<typeof this.query>): void {
    this.query = { ...this.query, ...patch, pageNumber: 1 };
    this.load();
  }

  goTo(pageNumber: number): void {
    this.query = { ...this.query, pageNumber };
    this.load();
  }

  openForm(user: UserProfile | null = null): void {
    this.editing.set(user);
    this.formOpen.set(true);
  }

  onSaved(): void {
    this.formOpen.set(false);
    this.load();
  }

  confirmToggle(): void {
    const user = this.toToggle();
    if (!user) return;
    this.toToggle.set(null);
    this.service.toggleStatus(user.id).subscribe({
      next: (u) => {
        this.toast.success(`${u.fullName} is now ${u.isActive ? 'active' : 'inactive'}.`);
        this.load();
      },
      error: () => {},
    });
  }
}
