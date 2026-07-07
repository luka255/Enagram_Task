import axios from 'axios';

const BASE_URL = import.meta.env.VITE_API_BASE_URL || '';

const http = axios.create({
  baseURL: BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  timeout: 15000,
});

export const accountsApi = {
  getAll: () => http.get('/api/accounts').then((r) => r.data),
};

export const transactionsApi = {
  getAll: () => http.get('/api/transactions').then((r) => r.data),
};

export const transfersApi = {
  create: (payload) => http.post('/api/transfers', payload).then((r) => r.data),
};
