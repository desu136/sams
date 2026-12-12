import { NavLink } from 'react-router-dom';
import { useAuth } from '../../hooks/useAuth';
import { hasAnyRole, SYSTEM_ROLES } from '../../utils/roles';

const NAV_ITEMS = [
  {
    to: '/dashboard',
    label: 'Dashboard',
    roles: [],
  },
  {
    to: '/users',
    label: 'Users & Roles',
    roles: [SYSTEM_ROLES.SYSTEM_ADMINISTRATOR],
  },
  {
    to: '/academic',
    label: 'Academic Structure',
    roles: [SYSTEM_ROLES.SYSTEM_ADMINISTRATOR, SYSTEM_ROLES.DEPARTMENT_HEAD],
  },
  {
    to: '/students',
    label: 'Students & Enrollments',
    roles: [SYSTEM_ROLES.SYSTEM_ADMINISTRATOR, SYSTEM_ROLES.DEPARTMENT_HEAD],
  },
  {
    to: '/courses',
    label: 'Courses & Schedules',
    roles: [SYSTEM_ROLES.SYSTEM_ADMINISTRATOR, SYSTEM_ROLES.DEPARTMENT_HEAD, SYSTEM_ROLES.INSTRUCTOR],
  },
  {
    to: '/attendance',
    label: 'Attendance',
    roles: [SYSTEM_ROLES.SYSTEM_ADMINISTRATOR, SYSTEM_ROLES.DEPARTMENT_HEAD, SYSTEM_ROLES.INSTRUCTOR],
  },
];

export default function Sidebar({ isOpen, onClose }) {
  const { user } = useAuth();
  const userRoles = user?.roles ?? [];

  return (
    <aside className={`app-sidebar ${isOpen ? 'open' : ''}`} aria-label="Main navigation">
      <div className="sidebar-section-label">Navigation</div>
      {NAV_ITEMS.filter((item) => hasAnyRole(userRoles, item.roles)).map((item) => (
        <NavLink
          key={item.to}
          to={item.to}
          onClick={onClose}
          className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}
        >
          <span>{item.label}</span>
        </NavLink>
      ))}
    </aside>
  );
}

