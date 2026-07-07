/**
 * AccountCard — displays one account's name and current balance.
 */
function AccountCard({ account }) {
  const formattedBalance = new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD',
  }).format(account.balance);

  const initials = account.accountHolderName
    .split(' ')
    .map((n) => n[0])
    .join('')
    .toUpperCase()
    .slice(0, 2);

  return (
    <div className="account-card">
      <div className="account-avatar">{initials}</div>
      <div className="account-info">
        <p className="account-name">{account.accountHolderName}</p>
        <p className="account-id">ID: {account.id.slice(0, 8)}…</p>
      </div>
      <div className="account-balance">{formattedBalance}</div>
    </div>
  );
}

/**
 * AccountsList — renders the grid of account cards.
 */
export default function AccountsList({ accounts, loading, error }) {
  if (loading) return <div className="section-state">Loading accounts…</div>;
  if (error)   return <div className="section-state section-state--error">{error}</div>;
  if (accounts.length === 0) return <div className="section-state">No accounts found.</div>;

  return (
    <section className="section">
      <h2 className="section-title">Accounts</h2>
      <div className="accounts-grid">
        {accounts.map((a) => (
          <AccountCard key={a.id} account={a} />
        ))}
      </div>
    </section>
  );
}
