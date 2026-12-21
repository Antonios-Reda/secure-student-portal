// A very small wrapper around fetch.
// Every request goes through here so the token handling lives in one place.

const BASE = import.meta.env.VITE_API_BASE ?? '';

export class ApiError extends Error {
  constructor(message, status, fields, reference) {
    super(message);
    this.status = status;
    this.fields = fields ?? {};
    // The short code the server prints in the log next to the full error details.
    this.reference = reference;
  }
}

export function getToken() {
  return localStorage.getItem('ssp_token');
}

export function setSession(token, user) {
  localStorage.setItem('ssp_token', token);
  localStorage.setItem('ssp_user', JSON.stringify(user));
}

export function clearSession() {
  localStorage.removeItem('ssp_token');
  localStorage.removeItem('ssp_user');
}

export function getStoredUser() {
  try {
    return JSON.parse(localStorage.getItem('ssp_user') ?? 'null');
  } catch {
    return null;
  }
}

/** Reads the message out of either { message } or an ASP.NET validation problem { errors }. */
function readError(data) {
  if (!data) return { message: 'Something went wrong. Please try again.', fields: {}, reference: null };
  if (data.errors) {
    const fields = {};
    Object.entries(data.errors).forEach(([key, value]) => {
      const name = key.charAt(0).toLowerCase() + key.slice(1);
      fields[name] = Array.isArray(value) ? value[0] : String(value);
    });
    const first = Object.values(fields)[0];
    return { message: first ?? 'Please check the highlighted fields.', fields, reference: data.reference ?? null };
  }
  return {
    message: data.message ?? data.title ?? 'Something went wrong. Please try again.',
    fields: {},
    reference: data.reference ?? null
  };
}

export async function api(path, { method = 'GET', body, auth = true } = {}) {
  const headers = { 'Content-Type': 'application/json' };
  const token = getToken();
  if (auth && token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(`${BASE}${path}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body)
  });

  if (response.status === 204) return null;

  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    const { message, fields, reference } = readError(data);
    if (response.status === 401) clearSession();
    throw new ApiError(message, response.status, fields, reference);
  }

  return data;
}

export const authApi = {
  login: (email, password) => api('/api/auth/login', { method: 'POST', body: { email, password }, auth: false }),
  register: (payload) => api('/api/auth/register', { method: 'POST', body: payload, auth: false }),
  logout: () => api('/api/auth/logout', { method: 'POST' })
};

export const profileApi = {
  get: () => api('/api/profile'),
  update: (payload) => api('/api/profile', { method: 'PUT', body: payload }),
  changePassword: (payload) => api('/api/profile/password', { method: 'PUT', body: payload })
};

export const adminApi = {
  students: (search = '') => api(`/api/admin/students?search=${encodeURIComponent(search)}`),
  stats: () => api('/api/admin/stats'),
  create: (payload) => api('/api/admin/students', { method: 'POST', body: payload }),
  update: (id, payload) => api(`/api/admin/students/${id}`, { method: 'PUT', body: payload }),
  remove: (id) => api(`/api/admin/students/${id}`, { method: 'DELETE' })
};

export const demoApi = {
  sqlInjection: (term) => api(`/api/security-demo/sql-injection?term=${encodeURIComponent(term)}`),
  encryption: (studentId = 1) => api(`/api/security-demo/encryption-sample?studentId=${studentId}`),
  crash: () => api('/api/security-demo/crash')
};
