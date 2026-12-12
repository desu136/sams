import { useAuth } from '../../hooks/useAuth';
import Button from '../common/Button';

export default function Navbar({ onToggleSidebar }) {
  const { user, isAuthenticated, logout } = useAuth();

  return (
    <header className="app-navbar">
      <div className="navbar-brand">
        <button
          type="button"
          className="menu-toggle"
          onClick={onToggleSidebar}
          aria-label="Toggle navigation menu"
        >
          Menu
        </button>
        <img src="/sams-crest.svg" alt="Haramaya University SAMS Crest" />
        <div className="navbar-title">
          <strong>SAMS — Haramaya University</strong>
          <span>Student Attendance Management System</span>
        </div>
      </div>

      <div className="navbar-actions">
        {isAuthenticated && user && (
          <>
            <span style={{ fontSize: '0.85rem', opacity: 0.9 }}>
              {user.firstName ? `${user.firstName} ${user.lastName}` : user.email}
            </span>
            <Button variant="ghost-light" onClick={logout}>
              Sign Out
            </Button>
          </>
        )}
      </div>
    </header>
  );
}

