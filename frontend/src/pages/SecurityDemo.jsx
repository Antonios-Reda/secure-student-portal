import { useEffect, useState } from 'react';
import Layout from '../components/Layout.jsx';
import { demoApi } from '../api.js';

const ATTACK = "' OR '1'='1";

export default function SecurityDemo() {
  const [term, setTerm] = useState('Ali');
  const [result, setResult] = useState(null);
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  const [encryption, setEncryption] = useState(null);
  const [crashResult, setCrashResult] = useState(null);

  useEffect(() => {
    demoApi.encryption(1).then(setEncryption).catch(() => {});
  }, []);

  async function runSqlDemo(value) {
    setTerm(value);
    setBusy(true);
    setError('');
    try {
      setResult(await demoApi.sqlInjection(value));
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  async function triggerCrash() {
    try {
      await demoApi.crash();
    } catch (err) {
      setCrashResult({ message: err.message, status: err.status, reference: err.reference });
    }
  }

  return (
    <Layout>
      <section className="hero-card">
        <div>
          <p className="eyebrow">Teaching page · administrator only</p>
          <h1>Security demonstrations</h1>
          <p className="muted">
            Live proof of the four requirements. Run this on the local test database only.
          </p>
        </div>
      </section>

      <section className="card">
        <h2>1 &amp; 3 · SQL injection: the unsafe query next to the safe one</h2>
        <p className="muted">
          The same search is executed twice. The unsafe version glues your text into the SQL string; the safe
          version sends it as a parameter.
        </p>

        <div className="toolbar">
          <button className="btn btn-secondary" onClick={() => runSqlDemo('Ali')}>Normal search: Ali</button>
          <button className="btn btn-danger" onClick={() => runSqlDemo(ATTACK)}>
            Attack input: &nbsp;<code>' OR '1'='1</code>
          </button>
          <input
            className="search-input"
            value={term}
            onChange={(event) => setTerm(event.target.value)}
            placeholder="Your own test input…"
          />
          <button className="btn btn-primary" onClick={() => runSqlDemo(term)} disabled={busy}>
            Run
          </button>
        </div>

        {error && <div className="alert alert-error">{error}</div>}

        {result && (
          <div className="grid-2-tight">
            <div className="code-panel code-danger">
              <h3>Unsafe · string concatenation</h3>
              <pre>{result.unsafe ? result.unsafe.sql : 'Disabled in this environment (Demo:EnableUnsafeEndpoints = false).'}</pre>
              {result.unsafe?.rows && (
                <p className="muted">
                  Rows returned: <b>{result.unsafe.rows.length}</b>
                  {result.unsafe.rows.length > 1 && ' → the WHERE clause became always true.'}
                </p>
              )}
              {result.unsafe?.error && <p className="field-error">Database error: {result.unsafe.error}</p>}
            </div>

            <div className="code-panel code-safe">
              <h3>Safe · parameterised query</h3>
              <pre>{result.safe.sql}</pre>
              <p className="muted">
                Parameter <code>@term</code> = <code>{result.safe.parameter}</code>
              </p>
              <p className="muted">
                Rows returned: <b>{result.safe.rows.length}</b>
                {result.safe.rows.length === 0 && ' → the attack text is treated as a name, not as SQL.'}
              </p>
              <ul className="mini-list">
                {result.safe.rows.map((row) => (
                  <li key={row}>{row}</li>
                ))}
              </ul>
            </div>
          </div>
        )}
      </section>

      <section className="card">
        <h2>4 · What the database really stores for the national ID</h2>
        {encryption ? (
          <div className="grid-2-tight">
            <div className="code-panel">
              <h3>Stored column value</h3>
              <pre className="wrap">{encryption.storedInDatabase}</pre>
              <p className="muted">{encryption.algorithm}</p>
            </div>
            <div className="code-panel code-safe">
              <h3>After decryption with the key file</h3>
              <pre>{encryption.decryptedInMemory}</pre>
              <p className="muted">{encryption.note}</p>
            </div>
          </div>
        ) : (
          <p className="muted">Loading…</p>
        )}
      </section>

      <section className="card">
        <h2>2 · Error handling: what the user sees when something breaks</h2>
        <p className="muted">
          The endpoint throws on purpose. The browser receives a short message and a reference code; the stack
          trace goes to <code>logs/app-*.log</code>.
        </p>
        <button className="btn btn-secondary" onClick={triggerCrash}>Trigger a server error</button>
        {crashResult && (
          <div className="alert alert-error">
            {crashResult.message}{' '}
            {crashResult.reference && (
              <>
                · Reference <b>{crashResult.reference}</b>
              </>
            )}{' '}
            {crashResult.status === 500 && '· HTTP 500 · the full details are in the application log only.'}
          </div>
        )}
      </section>
    </Layout>
  );
}
