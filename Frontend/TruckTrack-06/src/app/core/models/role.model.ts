// Single source of truth for allowed user roles (matches backend RoleType enum).
export const Roles = {
  Admin: 'Admin',
  Dispatcher: 'Dispatcher',
  Driver: 'Driver',
  Customer:'Customer',
} as const;

export type Role = (typeof Roles)[keyof typeof Roles];

export const ALL_ROLES: readonly Role[] = Object.values(Roles);

export function isRole(value: unknown): value is Role {
  return typeof value === 'string' && (ALL_ROLES as readonly string[]).includes(value);
}

export function normalizeRole(value: string | null | undefined): Role | null {
  if (!value) return null;
  const matched = ALL_ROLES.find(
    (role) => role.toLowerCase() === value.trim().toLowerCase()
  );
  return matched ?? null;
}