/**
 * Header — top navigation bar with branding.
 */
export default function Header() {
  return (
    <header className="header">
      <div className="header-inner">
        <div className="header-brand">
          <span className="header-logo">💸</span>
          <span className="header-title">MoneyTransfer</span>
        </div>
        <span className="header-tagline">Secure · Instant · Reliable</span>
      </div>
    </header>
  );
}
