const BASE = '/api';

// Token helpers
export const auth = {
  getToken: () => sessionStorage.getItem('tm_token'),
  getUser:  () => sessionStorage.getItem('tm_user'),
  setSession: (token, username) => {
    sessionStorage.setItem('tm_token', token);
    sessionStorage.setItem('tm_user', username);
  },
  clearSession: () => {
    sessionStorage.removeItem('tm_token');
    sessionStorage.removeItem('tm_user');
  },
  isLoggedIn: () => Boolean(sessionStorage.getItem('tm_token')),
};

async function request(path, options = {}) {
  const token = auth.getToken();
  const res = await fetch(`${BASE}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
    ...options,
  });

  if (res.status === 401) {
    auth.clearSession();
    window.location.reload();
    throw new Error('Session expired. Please log in again.');
  }

  if (!res.ok) {
    const err = await res.json().catch(() => ({ message: 'Request failed' }));
    throw new Error(err.message || `HTTP ${res.status}`);
  }
  if (res.status === 204) return null;
  return res.json();
}

export const api = {
  login: (username, password) =>
    request('/auth/login', { method: 'POST', body: JSON.stringify({ username, password }) }),

  getTasks: (params = {}) => {
    const qs = new URLSearchParams(
      Object.entries(params).filter(([, v]) => v !== '' && v != null)
    ).toString();
    return request(qs ? `/tasks?${qs}` : '/tasks');
  },
  getTask:    (id)       => request(`/tasks/${id}`),
  getSummary: ()         => request('/tasks/summary'),
  createTask: (data)     => request('/tasks',      { method: 'POST', body: JSON.stringify(data) }),
  updateTask: (id, data) => request(`/tasks/${id}`, { method: 'PUT',  body: JSON.stringify(data) }),
  deleteTask: (id)       => request(`/tasks/${id}`, { method: 'DELETE' }),
};
