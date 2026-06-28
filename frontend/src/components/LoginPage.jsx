import { useState } from 'react';
import { api, auth } from '../api/tasks';

export default function LoginPage({ onLogin }) {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError]       = useState(null);
  const [loading, setLoading]   = useState(false);

  const handleSubmit = async () => {
    if (!username || !password) { setError('Username and password are required'); return; }
    setLoading(true);
    setError(null);
    try {
      const res = await api.login(username, password);
      auth.setSession(res.token, res.username);
      onLogin(res.username);
    } catch (e) {
      setError(e.message);
    } finally {
      setLoading(false);
    }
  };

  const handleKey = (e) => { if (e.key === 'Enter') handleSubmit(); };

  return (
    <div className="login-page">
      <div className="login-card">
        <div className="login-brand">
          <span className="brand-mark">TM</span>
          <h1 className="brand-name">TaskManager</h1>
        </div>
        <p className="login-subtitle">Sign in to your team workspace</p>

        {error && <div className="form-api-error">{error}</div>}

        <div className="form-field">
          <label className="form-label">Username</label>
          <input
            className="form-input"
            type="text"
            placeholder="admin or user"
            value={username}
            onChange={e => setUsername(e.target.value)}
            onKeyDown={handleKey}
            autoFocus
          />
        </div>

        <div className="form-field">
          <label className="form-label">Password</label>
          <input
            className="form-input"
            type="password"
            placeholder="Password"
            value={password}
            onChange={e => setPassword(e.target.value)}
            onKeyDown={handleKey}
          />
        </div>

        <button className="btn btn-primary login-btn" onClick={handleSubmit} disabled={loading}>
          {loading ? 'Signing in…' : 'Sign in'}
        </button>

        <div className="login-hint">
          <p>Demo credentials:</p>
          <code>admin / Admin@123</code>
          <code>user / User@123</code>
        </div>
      </div>
    </div>
  );
}
