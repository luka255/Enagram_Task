import { useCallback } from 'react';
import { useAccounts } from '../hooks/useAccounts';
import { useTransactions } from '../hooks/useTransactions';
import { useTransfer } from '../hooks/useTransfer';
import AccountsList from '../components/AccountsList';
import TransactionHistory from '../components/TransactionHistory';
import TransferForm from '../components/TransferForm';
import Notification from '../components/Notification';

/**
 * Dashboard — the main page composing all domain sections.
 * Owns the refresh orchestration between hooks.
 */
export default function Dashboard() {
  const {
    accounts,
    loading: accountsLoading,
    error: accountsError,
    refetch: refetchAccounts,
  } = useAccounts();

  const {
    transactions,
    loading: txLoading,
    error: txError,
    refetch: refetchTransactions,
  } = useTransactions();

  // After a successful transfer, refresh both accounts (new balances) and transaction list
  const handleTransferSuccess = useCallback(() => {
    refetchAccounts();
    refetchTransactions();
  }, [refetchAccounts, refetchTransactions]);

  const { submitTransfer, submitting, notification, clearNotification } =
    useTransfer(handleTransferSuccess);

  return (
    <main className="dashboard">
      <Notification notification={notification} onDismiss={clearNotification} />

      <div className="dashboard-grid">
        {/* Left column: Transfer form */}
        <div className="dashboard-col dashboard-col--form">
          <TransferForm
            accounts={accounts}
            onSubmit={submitTransfer}
            submitting={submitting}
          />
        </div>

        {/* Right column: Accounts + Transactions */}
        <div className="dashboard-col dashboard-col--data">
          <AccountsList
            accounts={accounts}
            loading={accountsLoading}
            error={accountsError}
          />
          <TransactionHistory
            transactions={transactions}
            loading={txLoading}
            error={txError}
          />
        </div>
      </div>
    </main>
  );
}
