import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth.jsx';
import { authApi } from '../api.js';

export default function Layout({ children }) {
  const { user, isAdmin, signOut } = useAuth();
  const navigate = useNavigate();

  async function handleSignOut() {
    try {
      await authApi.logout();
    } catch {
      // The token may already be expired - the local session is cleared either way.
    }
    signOut();
    navigate('/login', { replace: true });
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <Link to={isAdmin ? '/admin' : '/'} className="brand">
          <span className="brand-mark" aria-hidden="true">
            <svg viewBox="0 0 24 24" width="19" height="19" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
              <rect x="4" y="10" width="16" height="10" rx="2" />
              <path d="M8 10V7a4 4 0 0 1 8 0v3" />
            </svg>
          </span>
          <span>
            Secure Student Portal
            <small>Software Security Project</small>
          </span>
        </Link>

        <nav className="topnav">
          {isAdmin ? (
            <>
              <NavLink to="/admin">Students</NavLink>
              <NavLink to="/security-demo">Security demo</NavLink>
            </>
          ) : (
            <NavLink to="/">My profile</NavLink>
          )}
        </nav>

        <div className="topbar-right">
          <span className="user-chip">
            {user?.displayName}
            <em>{user?.role}</em>
          </span>
          <button className="btn btn-ghost" onClick={handleSignOut}>
            Sign out
          </button>
        </div>
      </header>

      <main className="page">{children}</main>

      <footer className="footer">
        Secure Student Portal · React + ASP.NET Core · input validation, safe errors, parameterised SQL, AES-256-GCM
      </footer>
    </div>
  );
}
