export default function AlertBanner({ type = 'info', message, onClose }) {
  if (!message) return null;

  return (
    <div className={`alert-banner alert-${type}`} role="alert">
      <span>{message}</span>
      {onClose && (
        <button
          type="button"
          className="btn btn-secondary"
          style={{ padding: '0.25rem 0.6rem', fontSize: '0.8rem' }}
          onClick={onClose}
        >
          Dismiss
        </button>
      )}
    </div>
  );
}

