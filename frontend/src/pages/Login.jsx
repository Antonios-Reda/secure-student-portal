import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../api.js';
import { useAuth } from '../auth.jsx';

export default function Login() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  const { signIn } = useAuth();
  const navigate = useNavigate();

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');
    setBusy(true);
    try {
      const session = await authApi.login(email, password);
      signIn(session);
      navigate(session.role === 'Admin' ? '/admin' : '/', { replace: true });
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  function useDemo(demoEmail, demoPassword) {
    setEmail(demoEmail);
    setPassword(demoPassword);
    setError('');
  }

  return (
    <div className="auth-shell">
      <section className="auth-hero">
        <div className="auth-hero-inner">
          <span className="pill">Software Security · Graduation Project</span>
          <h1>
            Secure Student <span>Portal</span>
          </h1>
          <p>
            One small portal that shows four security ideas working together: input validation, safe error
            handling, parameterised SQL and AES-256-GCM encryption.
          </p>
          <ul className="hero-list">
            <li><b>Validation</b> on the server, not only in the browser</li>
            <li><b>Errors</b> that never leak SQL or stack traces</li>
            <li><b>Queries</b> built with parameters, never by gluing text</li>
            <li><b>Passwords</b> hashed with bcrypt, sensitive data encrypted</li>
          </ul>
        </div>
      </section>

      <section className="auth-panel">
        <form className="card auth-card" onSubmit={handleSubmit}>
          <h2>Sign in</h2>
          <p className="muted">Use your university account or the demo accounts below.</p>

          {error && <div className="alert alert-error">{error}</div>}

          <label className="field">
            <span>E-mail</span>
            <input
              type="email"
              value={email}
              autoComplete="username"
              onChange={(event) => setEmail(event.target.value)}
              placeholder="name@student.local"
              required
            />
          </label>

          <label className="field">
            <span>Password</span>
            <input
              type="password"
              value={password}
              autoComplete="current-password"
              onChange={(event) => setPassword(event.target.value)}
              placeholder="••••••••"
              required
            />
          </label>

          <button className="btn btn-primary btn-block" disabled={busy}>
            {busy ? 'Signing in…' : 'Sign in'}
          </button>

          <p className="muted center">
            No account yet? <Link to="/register">Create a student account</Link>
          </p>

          <div className="demo-box">
            <span className="demo-title">Demo accounts (created by the seeder)</span>
            <button type="button" className="demo-row" onClick={() => useDemo('admin@portal.local', 'Admin@12345')}>
              <b>Administrator</b>
              <code>admin@portal.local / Admin@12345</code>
            </button>
            <button type="button" className="demo-row" onClick={() => useDemo('antonios.reda@student.local', 'Student@12345')}>
              <b>Student</b>
              <code>antonios.reda@student.local / Student@12345</code>
            </button>
          </div>
        </form>
      </section>
    </div>
  );
}
