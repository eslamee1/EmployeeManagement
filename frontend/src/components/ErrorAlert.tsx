interface ErrorAlertProps {
  title?: string;
  message: string;
  traceId?: string;
  onRetry?: () => void;
}

export function ErrorAlert({ title = 'Something went wrong', message, traceId, onRetry }: ErrorAlertProps) {
  return (
    <div className="alert alert-error" role="alert">
      <div className="alert-body">
        <strong>{title}</strong>
        <p>{message}</p>
        {traceId ? <p className="alert-meta">Reference: {traceId}</p> : null}
      </div>
      {onRetry ? (
        <button type="button" className="button button-ghost" onClick={onRetry}>
          Try again
        </button>
      ) : null}
    </div>
  );
}
