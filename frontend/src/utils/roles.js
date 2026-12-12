export const SYSTEM_ROLES = {
  SYSTEM_ADMINISTRATOR: 'System Administrator',
  DEPARTMENT_HEAD: 'Department Head',
  INSTRUCTOR: 'Instructor',
};

export function hasAnyRole(userRoles = [], allowedRoles = []) {
  if (!allowedRoles.length) return true;
  return allowedRoles.some((role) => userRoles.includes(role));
}

