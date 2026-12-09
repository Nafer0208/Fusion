const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5029/api';

function getToken() {
  return localStorage.getItem('token');
}

function getHeaders() {
  const token = getToken();
  return {
    'Content-Type': 'application/json',
    ...(token && { Authorization: `Bearer ${token}` }),
  };
}

// ========== AUTH ==========
export async function login(email, password) {
  const response = await fetch(`${API_URL}/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password }),
  });

  if (!response.ok) {
    const error = await response.text();
    throw new Error(error || 'Error al iniciar sesión');
  }
  return response.json();
}

export async function register(nombre, email, password) {
  const response = await fetch(`${API_URL}/auth/register`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ nombre, email, password }),
  });

  if (!response.ok) {
    const error = await response.text();
    throw new Error(error || 'Error al registrarse');
  }
  return response.json();
}

export function logout() {
  localStorage.removeItem('token');
  localStorage.removeItem('user');
}

export function saveAuth(data) {
  localStorage.setItem('token', data.token);
  localStorage.setItem('user', JSON.stringify({
    nombre: data.nombre,
    email: data.email,
    rol: data.rol,
  }));
}

export function getUser() {
  const user = localStorage.getItem('user');
  return user ? JSON.parse(user) : null;
}

export function isAuthenticated() {
  return !!getToken();
}

// ========== PRODUCTOS ==========
export async function getProductos() {
  const response = await fetch(`${API_URL}/productos`, {
    headers: getHeaders(),
  });
  if (!response.ok) throw new Error('Error al obtener productos');
  return response.json();
}

export async function createProducto(producto) {
  const response = await fetch(`${API_URL}/productos`, {
    method: 'POST',
    headers: getHeaders(),
    body: JSON.stringify(producto),
  });
  if (!response.ok) throw new Error('Error al crear producto');
  return response.json();
}
