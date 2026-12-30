import { Role } from './role.model';

// UserProfileDto
export interface UserProfile {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  role: Role;
  photoUrl: string | null;
  licenceNumber: string | null;
  licenceExpiry: string | null;
  isActive: boolean;
}

// RegisterUserDto (Admin creates a user with a temporary password)
export interface RegisterUserRequest {
  fullName: string;
  email: string;
  phoneNumber: string;
  role: Role;
  temporaryPassword: string;
  licenceNumber?: string | null;
  licenceExpiry?: string | null;
}

// Optional alias if another part of the app expects CreateUserRequest
export type CreateUserRequest = RegisterUserRequest;

// UpdateProfileDto
export interface UpdateProfileRequest {
  fullName: string;
  phoneNumber: string;
  licenceNumber?: string | null;
  licenceExpiry?: string | null;
}

// ChangeUserRoleDto
export interface ChangeUserRoleRequest {
  role: Role;
}