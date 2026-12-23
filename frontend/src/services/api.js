

import axios from 'axios';
const API_URL = import.meta.env.VITE_API_URL;

const api = axios.create({ baseURL: `${API_URL}/api` });

// Send the login token with every request.
api.interceptors.request.use((config) => {
    const user = JSON.parse(localStorage.getItem('user'));
    if (user) config.headers.Authorization = `Bearer ${user.token}`;
    return config;
});

// If the token has expired, the API answers 401: clear it and go back to the login page.
api.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response?.status === 401 && !error.config.url.startsWith('/auth')) {
            localStorage.removeItem('user');
            window.location.href = '/login';
        }
        return Promise.reject(error);
    },
);

// Turns any failed request into a sentence the user can read.
export function errorMessage(error) {
    if (!error.response) return 'Cannot reach the server. Is the API running?';
    const { errors, detail } = error.response.data ?? {};
    if (errors) return Object.values(errors).flat().join(' ');
    return detail ?? 'Something went wrong. Try again.';
}

export const login = (email, password) =>
    api.post('/auth/login', { email, password }).then((r) => r.data);

export const register = (name, email, password) =>
    api.post('/auth/register', { name, email, password }).then((r) => r.data);

export const getCategories = () => api.get('/categories').then((r) => r.data);

export const saveCategory = ({ id, ...body }) =>
    id ? api.put(`/categories/${id}`, body) : api.post('/categories', body);

export const deleteCategory = (id) => api.delete(`/categories/${id}`);

export const getExpenses = (year, month) =>
    api.get('/expenses', { params: { year, month } }).then((r) => r.data);

export const getSummary = (year, month) =>
    api.get('/expenses/summary', { params: { year, month } }).then((r) => r.data);

export const saveExpense = ({ id, ...body }) =>
    id ? api.put(`/expenses/${id}`, body) : api.post('/expenses', body);

export const deleteExpense = (id) => api.delete(`/expenses/${id}`);
