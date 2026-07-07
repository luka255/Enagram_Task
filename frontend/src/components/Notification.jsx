/**
 * Notification banner — displays success or error feedback after a transfer.
 */
export default function Notification({ notification, onDismiss }) {
  if (!notification) return null;

  const isSuccess = notification.type === 'success';

  return (
    <div className={`notification notification--${notification.type}`} role="alert">
      <span className="notification-icon">{isSuccess ? '✅' : '❌'}</span>
      <span className="notification-message">{notification.message}</span>
      <button className="notification-close" onClick={onDismiss} aria-label="Dismiss">
        ✕
      </button>
    </div>
  );
}
