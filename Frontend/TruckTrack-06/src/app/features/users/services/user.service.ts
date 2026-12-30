import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { QueryParams, PagedResult } from '../../../core/models/pagination.model';
import {
  CreateUserRequest,
  UpdateProfileRequest,
  UserProfile,
} from '../../../core/models/user.model';
import { Role } from '../../../core/models/role.model';
import { cleanParams } from '../../../core/utils/http.utils';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly api = inject(ApiService);

  getUsers(query: QueryParams) {
    return this.api.get<PagedResult<UserProfile>>('users', {
      params: cleanParams(query),
    });
  }


  getDrivers() {
  return this.api.get<UserProfile[]>('users/drivers', {
    skipErrorToast: true,
  });
}

  getMe() {
    return this.api.get<UserProfile>('users/me');
  }

  create(body: CreateUserRequest) {
    return this.api.post<UserProfile>('users', body);
  }

  updateProfile(id: number, body: UpdateProfileRequest) {
    return this.api.put<UserProfile>(`users/${id}/profile`, body);
  }

  uploadPhoto(id: number, file: File) {
    const form = new FormData();
    form.append('File', file);
    return this.api.patch<UserProfile>(`users/${id}/photo`, form);
  }

  deletePhoto(id: number) {
    return this.api.delete<UserProfile>(`users/${id}/photo`);
  }

  changeEmail(id: number, email: string) {
    return this.api.patch<UserProfile>(`users/${id}/email`, { email });
  }

  changeRole(id: number, role: Role) {
    return this.api.patch<UserProfile>(`users/${id}/role`, { role });
  }

  toggleStatus(id: number) {
    return this.api.patch<UserProfile>(`users/${id}/toggle-status`);
  }

  changePassword(currentPassword: string, newPassword: string) {
    return this.api.post<void>('auth/change-password', {
      currentPassword,
      newPassword,
    });
  }
}
