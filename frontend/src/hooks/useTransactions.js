import { useState, useEffect, useCallback } from 'react';
import { transactionsApi } from '../services/api';

/**
 * Custom hook for fetching and caching the transaction audit log.
 * Returns transactions, loading state, error, and a refetch function.
 */
export function useTransactions() {
  const [transactions, setTransactions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const fetchTransactions = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await transactionsApi.getAll();
      setTransactions(data);
    } catch {
      setError('Failed to load transactions.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchTransactions();
  }, [fetchTransactions]);

  return { transactions, loading, error, refetch: fetchTransactions };
}
