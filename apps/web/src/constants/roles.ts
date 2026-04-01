export const USER_ROLES = {
  ADMIN: 'Admin',
  USER: 'User'
} as const;

export type UserRole = typeof USER_ROLES[keyof typeof USER_ROLES];

// Helper functions for role checking
export const isAdmin = (role?: string): boolean => {
  return role === USER_ROLES.ADMIN;
};

export const isUser = (role?: string): boolean => {
  return role === USER_ROLES.USER;
};