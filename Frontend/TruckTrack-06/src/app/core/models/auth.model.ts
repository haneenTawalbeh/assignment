import { Role } from '../models/role.model';

// LoginDto
export interface LoginRequest {
  email: string;
  password: string;
}

// AuthResponseDto
export interface AuthResponse {
  token: string;
  fullName: string;
  email: string;
  role: Role;
  mustChangePassword: boolean;
}

// ChangePasswordDto
export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResetPasswordRequest {
  email: string;
  token: string;
  newPassword: string;
}