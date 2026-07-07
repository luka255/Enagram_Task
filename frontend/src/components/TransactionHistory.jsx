/**
 * TransactionHistory — displays the full audit log in a table.
 */
export default function TransactionHistory({ transactions, loading, error }) {
  const formatCurrency = (amount) =>
    new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount);

  const formatDate = (iso) =>
    new Date(iso).toLocaleString('en-US', {
      dateStyle: 'medium',
      timeStyle: 'short',
    });

  if (loading) return <div className="section-state">Loading transactions…</div>;
  if (error)   return <div className="section-state section-state--error">{error}</div>;

  return (
    <section className="section">
      <h2 className="section-title">Transaction History</h2>
      {transactions.length === 0 ? (
        <div className="section-state">No transactions yet. Make your first transfer!</div>
      ) : (
        <div className="table-wrapper">
          <table className="tx-table">
            <thead>
              <tr>
                <th>Date</th>
                <th>From</th>
                <th>To</th>
                <th>Amount</th>
                <th>Status</th>
                <th>Notes</th>
              </tr>
            </thead>
            <tbody>
              {transactions.map((tx) => (
                <tr key={tx.id}>
                  <td className="tx-date">{formatDate(tx.createdAt)}</td>
                  <td>{tx.senderAccountHolderName}</td>
                  <td>{tx.receiverAccountHolderName}</td>
                  <td className="tx-amount">{formatCurrency(tx.amount)}</td>
                  <td>
                    <span className={`status-badge status-badge--${tx.status.toLowerCase()}`}>
                      {tx.status}
                    </span>
                  </td>
                  <td className="tx-reason">{tx.failureReason ?? '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}
