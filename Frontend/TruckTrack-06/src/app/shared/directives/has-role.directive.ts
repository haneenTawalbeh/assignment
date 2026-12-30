import {
  Directive,
  Input,
  TemplateRef,
  ViewContainerRef,
  effect,
  inject,
  signal,
} from '@angular/core';
import { Role, normalizeRole } from '../../core/models/role.model';
import { AuthService } from '../../core/services/auth.service';

@Directive({
  selector: '[appHasRole]',
  standalone: true,
})
export class HasRoleDirective {
  private readonly templateRef = inject(TemplateRef<unknown>);
  private readonly viewContainer = inject(ViewContainerRef);
  private readonly authService = inject(AuthService);

  private readonly allowedRolesSignal = signal<readonly Role[]>([]);
  private hasView = false;

  constructor() {
    effect(() => {
      const allowed = this.allowedRolesSignal();
      const userRole = this.authService.normalizedRole();

      const isAllowed =
        this.authService.isAuthenticated() &&
        !!userRole &&
        allowed.includes(userRole);

      if (isAllowed && !this.hasView) {
        this.viewContainer.createEmbeddedView(this.templateRef);
        this.hasView = true;
      } else if (!isAllowed && this.hasView) {
        this.viewContainer.clear();
        this.hasView = false;
      }
    });
  }

  @Input()
  set appHasRole(allowedRoles: Role | string | readonly (Role | string)[]) {
    const rawList = Array.isArray(allowedRoles) ? allowedRoles : [allowedRoles];
    const normalized = rawList
      .map((role) => normalizeRole(String(role)))
      .filter((role): role is Role => role !== null);

    this.allowedRolesSignal.set(normalized);
  }
}
