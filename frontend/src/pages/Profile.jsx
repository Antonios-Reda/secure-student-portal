import { useEffect, useState } from 'react';
import Layout from '../components/Layout.jsx';
import { profileApi } from '../api.js';

export default function Profile() {
  const [profile, setProfile] = useState(null);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [contact, setContact] = useState({ phone: '', address: '' });
  const [passwords, setPasswords] = useState({ currentPassword: '', newPassword: '', confirmPassword: '' });
  const [passwordErrors, setPasswordErrors] = useState({});
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    profileApi
      .get()
      .then((data) => {
        setProfile(data);
        setContact({ phone: data.phone ?? '', address: data.address ?? '' });
      })
      .catch((err) => setError(err.message));
  }, []);

  async function saveContact(event) {
    event.preventDefault();
    setError('');
    setNotice('');
    setBusy(true);
    try {
      const updated = await profileApi.update(contact);
      setProfile(updated);
      setNotice('Your contact details were saved.');
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  async function changePassword(event) {
    event.preventDefault();
    setError('');
    setNotice('');
    setPasswordErrors({});
    setBusy(true);
    try {
      await profileApi.changePassword(passwords);
      setPasswords({ currentPassword: '', newPassword: '', confirmPassword: '' });
      setNotice('Your password was changed.');
    } catch (err) {
      setError(err.message);
      setPasswordErrors(err.fields ?? {});
    } finally {
      setBusy(false);
    }
  }

  if (error && !profile) {
    return (
      <Layout>
        <div className="alert alert-error">{error}</div>
      </Layout>
    );
  }

  if (!profile) {
    return (
      <Layout>
        <div className="card">Loading your profile…</div>
      </Layout>
    );
  }

  const average =
    profile.grades.length === 0
      ? 0
      : Math.round((profile.grades.reduce((sum, grade) => sum + grade.score, 0) / profile.grades.length) * 10) / 10;

  return (
    <Layout>
      <section className="hero-card">
        <div>
          <p className="eyebrow">Student profile</p>
          <h1>{profile.fullName}</h1>
          <p className="muted">
            {profile.studentNumber} · {profile.department} · Level {profile.level}
          </p>
        </div>
        <div className="hero-stats">
          <div>
            <span>GPA</span>
            <strong>{profile.gpa.toFixed(2)}</strong>
          </div>
          <div>
            <span>Average</span>
            <strong>{average}%</strong>
          </div>
          <div>
            <span>Courses</span>
            <strong>{profile.grades.length}</strong>
          </div>
        </div>
      </section>

      {notice && <div className="alert alert-success">{notice}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      <div className="grid-2">
        <section className="card">
          <h2>Personal information</h2>
          <p className="muted">Fields marked read-only can only be changed by the administrator.</p>

          <dl className="detail-list">
            <div>
              <dt>Full name</dt>
              <dd>{profile.fullName} <span className="tag">read-only</span></dd>
            </div>
            <div>
              <dt>E-mail</dt>
              <dd>{profile.email} <span className="tag">read-only</span></dd>
            </div>
            <div>
              <dt>Student number</dt>
              <dd>{profile.studentNumber} <span className="tag">read-only</span></dd>
            </div>
            <div>
              <dt>Department</dt>
              <dd>{profile.department} <span className="tag">read-only</span></dd>
            </div>
            <div>
              <dt>Level</dt>
              <dd>{profile.level} <span className="tag">read-only</span></dd>
            </div>
            <div>
              <dt>National ID</dt>
              <dd>
                {profile.nationalId} <span className="tag tag-secure">AES-256-GCM</span>
              </dd>
            </div>
          </dl>

          <form className="stack" onSubmit={saveContact}>
            <h3>Update your contact details</h3>
            <label className="field">
              <span>Mobile</span>
              <input
                value={contact.phone}
                onChange={(event) => setContact({ ...contact, phone: event.target.value })}
                placeholder="01012345678"
              />
            </label>
            <label className="field">
              <span>Address</span>
              <input
                value={contact.address}
                onChange={(event) => setContact({ ...contact, address: event.target.value })}
                placeholder="Cairo, Egypt"
              />
            </label>
            <button className="btn btn-primary" disabled={busy}>
              Save contact details
            </button>
          </form>
        </section>

        <section className="card">
          <h2>Grades</h2>
          <p className="muted">Academic records are managed by the administrator.</p>

          <table className="table">
            <thead>
              <tr>
                <th>Course</th>
                <th>Hours</th>
                <th>Semester</th>
                <th className="right">Score</th>
              </tr>
            </thead>
            <tbody>
              {profile.grades.map((grade) => (
                <tr key={grade.id}>
                  <td>{grade.courseName}</td>
                  <td>{grade.creditHours}</td>
                  <td>{grade.semester}</td>
                  <td className="right">
                    <span className={`score ${grade.score >= 85 ? 'score-good' : grade.score >= 70 ? 'score-ok' : 'score-low'}`}>
                      {grade.score}
                    </span>
                  </td>
                </tr>
              ))}
              {profile.grades.length === 0 && (
                <tr>
                  <td colSpan="4" className="muted">No grades recorded yet.</td>
                </tr>
              )}
            </tbody>
          </table>

          <form className="stack" onSubmit={changePassword}>
            <h3>Change password</h3>
            <label className="field">
              <span>Current password</span>
              <input
                type="password"
                value={passwords.currentPassword}
                onChange={(event) => setPasswords({ ...passwords, currentPassword: event.target.value })}
              />
              {passwordErrors.currentPassword && <em className="field-error">{passwordErrors.currentPassword}</em>}
            </label>
            <label className="field">
              <span>New password</span>
              <input
                type="password"
                value={passwords.newPassword}
                onChange={(event) => setPasswords({ ...passwords, newPassword: event.target.value })}
              />
              {passwordErrors.newPassword && <em className="field-error">{passwordErrors.newPassword}</em>}
            </label>
            <label className="field">
              <span>Confirm new password</span>
              <input
                type="password"
                value={passwords.confirmPassword}
                onChange={(event) => setPasswords({ ...passwords, confirmPassword: event.target.value })}
              />
              {passwordErrors.confirmPassword && <em className="field-error">{passwordErrors.confirmPassword}</em>}
            </label>
            <button className="btn btn-secondary" disabled={busy}>
              Change password
            </button>
          </form>
        </section>
      </div>
    </Layout>
  );
}
