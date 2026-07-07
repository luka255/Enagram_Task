import { useState, useEffect, useCallback } from 'react';
import { accountsApi } from '../services/api';

/**
 * Custom hook for fetching and caching the list of accounts.
 * Returns accounts, loading state, error, and a refetch function.
 */
export function useAccounts() {
  const [accounts, setAccounts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const fetchAccounts = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await accountsApi.getAll();
      setAccounts(data);
    } catch {
      setError('Failed to load accounts. Please check your connection.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchAccounts();
  }, [fetchAccounts]);

  return { accounts, loading, error, refetch: fetchAccounts };
}
