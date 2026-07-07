import { useState } from 'react';
import { transfersApi } from '../services/api';

/**
 * Custom hook for submitting a transfer.
 * @param {Function} onSuccess - Callback invoked after a successful transfer
 *                               (used to trigger account + transaction list refresh).
 */
export function useTransfer(onSuccess) {
  const [submitting, setSubmitting] = useState(false);
  const [notification, setNotification] = useState(null); // { type: 'success'|'error', message }

  const submitTransfer = async ({ senderAccountId, receiverAccountId, amount }) => {
    setSubmitting(true);
    setNotification(null);
    try {
      const res = await transfersApi.create({
        senderAccountId,
        receiverAccountId,
        amount: parseFloat(amount),
      });
      setNotification({ type: 'success', message: res.message });
      onSuccess?.();
    } catch (err) {
      const message =
        err.response?.data?.error ?? 'An unexpected error occurred. Please try again.';
      setNotification({ type: 'error', message });
    } finally {
      setSubmitting(false);
    }
  };

  const clearNotification = () => setNotification(null);

  return { submitTransfer, submitting, notification, clearNotification };
}
