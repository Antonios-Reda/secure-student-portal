import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../api.js';
import { useAuth } from '../auth.jsx';

const emptyForm = {
  fullName: '',
  email: '',
  studentNumber: '',
  nationalId: '',
  phone: '',
  password: '',
  confirmPassword: ''
};

// The browser checks the same rules as the server so the user gets an answer
// immediately. The server still checks everything again - this copy is a
// convenience, never a security control.
function validate(form) {
  const errors = {};
  if (form.fullName.trim().length < 3) errors.fullName = 'Enter your full name.';
  if (!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(form.email)) errors.email = 'Enter a valid e-mail address.';
  if (!/^STU-\d{4}-\d{3}$/.test(form.studentNumber.toUpperCase())) errors.studentNumber = 'Format: STU-2026-001';
  if (!/^\d{14}$/.test(form.nationalId)) errors.nationalId = 'Exactly 14 digits.';
  if (form.phone && !/^01[0125][0-9]{8}$/.test(form.phone)) errors.phone = 'Example: 01012345678';
  if (form.password.length < 8) errors.password = 'At least 8 characters.';
  else if (!/[A-Z]/.test(form.password)) errors.password = 'Add one capital letter.';
  else if (!/[a-z]/.test(form.password)) errors.password = 'Add one small letter.';
  else if (!/[0-9]/.test(form.password)) errors.password = 'Add one number.';
  if (form.password !== form.confirmPassword) errors.confirmPassword = 'The two passwords do not match.';
  return errors;
}

export default function Register() {
  const [form, setForm] = useState(emptyForm);
  const [errors, setErrors] = useState({});
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  const { signIn } = useAuth();
  const navigate = useNavigate();

  function update(name, value) {
    setForm((current) => ({ ...current, [name]: value }));
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');
    const localErrors = validate(form);
    setErrors(localErrors);
    if (Object.keys(localErrors).length > 0) return;

    setBusy(true);
    try {
      const session = await authApi.register(form);
      signIn(session);
      navigate('/', { replace: true });
    } catch (err) {
      setError(err.message);
      setErrors(err.fields ?? {});
    } finally {
      setBusy(false);
    }
  }

  const field = (name, label, props = {}) => (
    <label className="field">
      <span>{label}</span>
      <input
        value={form[name]}
        onChange={(event) => update(name, event.target.value)}
        className={errors[name] ? 'input-invalid' : ''}
        {...props}
      />
      {errors[name] && <em className="field-error">{errors[name]}</em>}
    </label>
  );

  return (
    <div className="auth-shell">
      <section className="auth-hero">
        <div className="auth-hero-inner">
          <span className="pill">New student</span>
          <h1>Create your account</h1>
          <p>
            Everything you type here is validated twice: once in the browser for a quick message, and once on
            the server because the browser can always be bypassed.
          </p>
          <ul className="hero-list">
            <li>Student number must look like <b>STU-2026-001</b></li>
            <li>Password: 8+ characters, upper case, lower case, number</li>
            <li>National ID: 14 digits, stored <b>encrypted</b> with AES-256-GCM</li>
          </ul>
        </div>
      </section>

      <section className="auth-panel">
        <form className="card auth-card" onSubmit={handleSubmit} noValidate>
          <h2>Registration</h2>
          <p className="muted">All fields marked with a rule are checked on the server.</p>

          {error && <div className="alert alert-error">{error}</div>}

          {field('fullName', 'Full name', { placeholder: 'Antonios Reda' })}
          {field('email', 'E-mail', { type: 'email', placeholder: 'name@student.local' })}
          {field('studentNumber', 'Student number', { placeholder: 'STU-2026-007' })}
          {field('nationalId', 'National ID', { placeholder: '14 digits', inputMode: 'numeric' })}
          {field('phone', 'Mobile (optional)', { placeholder: '01012345678' })}
          {field('password', 'Password', { type: 'password' })}
          {field('confirmPassword', 'Confirm password', { type: 'password' })}

          <button className="btn btn-primary btn-block" disabled={busy}>
            {busy ? 'Creating account…' : 'Create account'}
          </button>

          <p className="muted center">
            Already registered? <Link to="/login">Sign in</Link>
          </p>
        </form>
      </section>
    </div>
  );
}
