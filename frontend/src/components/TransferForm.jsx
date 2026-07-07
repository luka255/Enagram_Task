import { useState } from 'react';

/**
 * TransferForm — collects sender, receiver, and amount, then calls onSubmit.
 */
export default function TransferForm({ accounts, onSubmit, submitting }) {
  const [senderAccountId, setSender] = useState('');
  const [receiverAccountId, setReceiver] = useState('');
  const [amount, setAmount] = useState('');
  const [validationError, setValidationError] = useState('');

  const handleSubmit = (e) => {
    e.preventDefault();
    setValidationError('');

    if (!senderAccountId || !receiverAccountId || !amount) {
      setValidationError('Please fill in all fields.');
      return;
    }
    if (senderAccountId === receiverAccountId) {
      setValidationError('Sender and receiver must be different accounts.');
      return;
    }
    if (parseFloat(amount) <= 0) {
      setValidationError('Amount must be greater than zero.');
      return;
    }

    onSubmit({ senderAccountId, receiverAccountId, amount });
  };

  const handleReset = () => {
    setSender('');
    setReceiver('');
    setAmount('');
    setValidationError('');
  };

  return (
    <section className="section">
      <h2 className="section-title">New Transfer</h2>
      <form className="transfer-form" onSubmit={handleSubmit} noValidate>
        <div className="form-group">
          <label htmlFor="sender-select" className="form-label">
            From Account
          </label>
          <select
            id="sender-select"
            className="form-select"
            value={senderAccountId}
            onChange={(e) => setSender(e.target.value)}
            disabled={submitting}
            required
          >
            <option value="">— Select sender —</option>
            {accounts.map((a) => (
              <option key={a.id} value={a.id}>
                {a.accountHolderName} (${a.balance.toFixed(2)})
              </option>
            ))}
          </select>
        </div>

        <div className="form-group">
          <label htmlFor="receiver-select" className="form-label">
            To Account
          </label>
          <select
            id="receiver-select"
            className="form-select"
            value={receiverAccountId}
            onChange={(e) => setReceiver(e.target.value)}
            disabled={submitting}
            required
          >
            <option value="">— Select receiver —</option>
            {accounts.map((a) => (
              <option key={a.id} value={a.id}>
                {a.accountHolderName} (${a.balance.toFixed(2)})
              </option>
            ))}
          </select>
        </div>

        <div className="form-group">
          <label htmlFor="amount-input" className="form-label">
            Amount (USD)
          </label>
          <input
            id="amount-input"
            type="number"
            className="form-input"
            placeholder="0.00"
            min="0.01"
            step="0.01"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            disabled={submitting}
            required
          />
        </div>

        {validationError && (
          <p className="form-validation-error">{validationError}</p>
        )}

        <div className="form-actions">
          <button
            type="button"
            className="btn btn--secondary"
            onClick={handleReset}
            disabled={submitting}
          >
            Reset
          </button>
          <button
            type="submit"
            className="btn btn--primary"
            disabled={submitting || accounts.length < 2}
          >
            {submitting ? 'Processing…' : 'Send Money'}
          </button>
        </div>
      </form>
    </section>
  );
}
