import { useCallback, useEffect, useState } from 'react';
import Layout from '../components/Layout.jsx';
import { adminApi } from '../api.js';

const emptyForm = {
  fullName: '',
  email: '',
  studentNumber: '',
  nationalId: '',
  department: 'Computer Science',
  level: 1,
  gpa: 0,
  phone: '',
  address: '',
  initialPassword: ''
};

export default function Admin() {
  const [students, setStudents] = useState([]);
  const [total, setTotal] = useState(0);
  const [stats, setStats] = useState({ students: 0, grades: 0, averageGpa: 0 });
  const [search, setSearch] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [busy, setBusy] = useState(false);

  const [panelOpen, setPanelOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form, setForm] = useState(emptyForm);
  const [formErrors, setFormErrors] = useState({});

  const load = useCallback(async (term = '') => {
    // The list and the counters are loaded independently: if one call fails, the other still
    // renders, and the page shows exactly which part broke instead of an empty table.
    const [pageResult, statsResult] = await Promise.allSettled([adminApi.students(term), adminApi.stats()]);

    if (pageResult.status === 'fulfilled') {
      setStudents(pageResult.value.items);
      setTotal(pageResult.value.total);
    } else {
      setStudents([]);
      setTotal(0);
      setError(pageResult.reason.message);
    }

    if (statsResult.status === 'fulfilled') {
      setStats(statsResult.value);
    } else if (pageResult.status === 'fulfilled') {
      setError(statsResult.reason.message);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  function openCreate() {
    setEditing(null);
    setForm(emptyForm);
    setFormErrors({});
    setPanelOpen(true);
  }

  function openEdit(student) {
    setEditing(student);
    setForm({
      fullName: student.fullName,
      email: student.email,
      studentNumber: student.studentNumber,
      nationalId: '',
      department: student.department,
      level: student.level,
      gpa: student.gpa,
      phone: student.phone ?? '',
      address: student.address ?? '',
      initialPassword: ''
    });
    setFormErrors({});
    setPanelOpen(true);
  }

  async function save(event) {
    event.preventDefault();
    setError('');
    setNotice('');
    setFormErrors({});
    setBusy(true);
    try {
      if (editing) {
        const updated = await adminApi.update(editing.id, form);
        setStudents((current) => current.map((item) => (item.id === updated.id ? updated : item)));
        setNotice(`Updated ${updated.fullName}.`);
      } else {
        const created = await adminApi.create(form);
        setNotice(`Created ${created.fullName} (${created.studentNumber}).`);
      }
      setPanelOpen(false);
      await load(search);
    } catch (err) {
      setError(err.message);
      setFormErrors(err.fields ?? {});
    } finally {
      setBusy(false);
    }
  }

  async function remove(student) {
    if (!window.confirm(`Delete ${student.fullName} (${student.studentNumber}) and the login account?`)) return;
    setError('');
    setNotice('');
    try {
      await adminApi.remove(student.id);
      setNotice(`Deleted ${student.fullName}.`);
      await load(search);
    } catch (err) {
      setError(err.message);
    }
  }

  function submitSearch(event) {
    event.preventDefault();
    load(search);
  }

  const field = (name, label, props = {}) => (
    <label className="field">
      <span>{label}</span>
      <input
        value={form[name]}
        onChange={(event) => setForm({ ...form, [name]: event.target.value })}
        className={formErrors[name] ? 'input-invalid' : ''}
        {...props}
      />
      {formErrors[name] && <em className="field-error">{formErrors[name]}</em>}
    </label>
  );

  return (
    <Layout>
      <section className="hero-card hero-card-admin">
        <div>
          <p className="eyebrow">Administrator dashboard</p>
          <h1>Student records</h1>
          <p className="muted">Add, edit, delete and search. Every action is written to the application log.</p>
        </div>
        <button className="btn btn-primary" onClick={openCreate}>
          + Add student
        </button>
      </section>

      <section className="stat-row">
        <div className="stat-card">
          <span>Students</span>
          <strong>{stats.students}</strong>
        </div>
        <div className="stat-card">
          <span>Grade records</span>
          <strong>{stats.grades}</strong>
        </div>
        <div className="stat-card">
          <span>Average GPA</span>
          <strong>{Number(stats.averageGpa).toFixed(2)}</strong>
        </div>
        <div className="stat-card">
          <span>Matching search</span>
          <strong>{total}</strong>
        </div>
      </section>

      {notice && <div className="alert alert-success">{notice}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      <section className="card">
        <form className="toolbar" onSubmit={submitSearch}>
          <input
            className="search-input"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by name or student number…"
          />
          <button className="btn btn-secondary">Search</button>
          <button
            type="button"
            className="btn btn-ghost"
            onClick={() => {
              setSearch('');
              load('');
            }}
          >
            Clear
          </button>
        </form>

        <table className="table table-hover">
          <thead>
            <tr>
              <th>Student No.</th>
              <th>Name</th>
              <th>E-mail</th>
              <th>Department</th>
              <th className="center">Level</th>
              <th className="right">GPA</th>
              <th>National ID</th>
              <th className="right">Actions</th>
            </tr>
          </thead>
          <tbody>
            {students.map((student) => (
              <tr key={student.id}>
                <td><code>{student.studentNumber}</code></td>
                <td>{student.fullName}</td>
                <td className="muted">{student.email}</td>
                <td>{student.department}</td>
                <td className="center">{student.level}</td>
                <td className="right">{student.gpa.toFixed(2)}</td>
                <td className="muted"><code>{student.nationalIdMasked}</code></td>
                <td className="right actions">
                  <button className="btn btn-small" onClick={() => openEdit(student)}>Edit</button>
                  <button className="btn btn-small btn-danger" onClick={() => remove(student)}>Delete</button>
                </td>
              </tr>
            ))}
            {students.length === 0 && (
              <tr>
                <td colSpan="8" className="muted center">No students match this search.</td>
              </tr>
            )}
          </tbody>
        </table>
      </section>

      {panelOpen && (
        <div className="modal-backdrop" onClick={() => setPanelOpen(false)}>
          <form className="modal card" onClick={(event) => event.stopPropagation()} onSubmit={save}>
            <h2>{editing ? `Edit ${editing.fullName}` : 'Add a student'}</h2>
            <p className="muted">
              {editing
                ? 'Only the academic and contact fields can be changed here.'
                : 'The login account is created with the password below (default Student@12345).'}
            </p>

            {error && <div className="alert alert-error">{error}</div>}

            <div className="grid-2-tight">
              {field('fullName', 'Full name')}
              {!editing && field('email', 'E-mail', { type: 'email' })}
              {!editing && field('studentNumber', 'Student number', { placeholder: 'STU-2026-007' })}
              {!editing && field('nationalId', 'National ID', { placeholder: '14 digits' })}
              {field('department', 'Department')}
              {field('level', 'Level', { type: 'number', min: 1, max: 5 })}
              {field('gpa', 'GPA', { type: 'number', step: '0.01', min: 0, max: 4 })}
              {field('phone', 'Mobile')}
              {field('address', 'Address')}
              {!editing && field('initialPassword', 'Initial password (optional)', { type: 'password' })}
            </div>

            <div className="modal-actions">
              <button type="button" className="btn btn-ghost" onClick={() => setPanelOpen(false)}>
                Cancel
              </button>
              <button className="btn btn-primary" disabled={busy}>
                {editing ? 'Save changes' : 'Create student'}
              </button>
            </div>
          </form>
        </div>
      )}
    </Layout>
  );
}
