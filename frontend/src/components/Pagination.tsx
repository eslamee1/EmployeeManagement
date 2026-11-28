interface PaginationProps {
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  onPageChange: (page: number) => void;
}

export function Pagination({
  pageNumber,
  pageSize,
  totalCount,
  totalPages,
  onPageChange,
}: PaginationProps) {
  if (totalCount === 0) {
    return null;
  }

  const firstItem = (pageNumber - 1) * pageSize + 1;
  const lastItem = Math.min(pageNumber * pageSize, totalCount);

  return (
    <div className="pagination">
      <p className="pagination-summary">
        Showing <strong>{firstItem}–{lastItem}</strong> of <strong>{totalCount}</strong>
      </p>
      <div className="pagination-controls">
        <button
          type="button"
          className="button button-ghost"
          onClick={() => onPageChange(pageNumber - 1)}
          disabled={pageNumber <= 1}
        >
          Previous
        </button>
        <span className="pagination-page">
          Page {pageNumber} of {Math.max(totalPages, 1)}
        </span>
        <button
          type="button"
          className="button button-ghost"
          onClick={() => onPageChange(pageNumber + 1)}
          disabled={pageNumber >= totalPages}
        >
          Next
        </button>
      </div>
    </div>
  );
}
