import { PRIORITY_META, STATUS_META } from '../types/constants';

export default function SummaryPanel({ summary, onClose }) {
  const statuses = [...new Set(summary.map(s => s.status))];
  const priorities = [...new Set(summary.map(s => s.priority))];
  const total = summary.reduce((acc, s) => acc + s.count, 0);

  const getCount = (status, priority) =>
    summary.find(s => s.status === status && s.priority === priority)?.count ?? 0;

  const priorityOrder = ['Critical', 'High', 'Medium', 'Low'];
  const sortedPriorities = priorities.sort((a, b) =>
    priorityOrder.indexOf(a) - priorityOrder.indexOf(b)
  );

  return (
    <div className="modal-overlay" onClick={e => e.target === e.currentTarget && onClose()}>
      <div className="modal modal-wide">
        <div className="modal-header">
          <h2 className="modal-title">Task summary</h2>
          <button className="icon-btn" onClick={onClose}>✕</button>
        </div>
        <div className="modal-body">
          <p className="summary-desc">
            {total} total active tasks, broken down by status and priority.
          </p>
          <div className="summary-table-wrap">
            <table className="summary-table">
              <thead>
                <tr>
                  <th>Status \ Priority</th>
                  {sortedPriorities.map(p => {
                    const meta = PRIORITY_META[p];
                    return (
                      <th key={p}>
                        <span className="priority-badge" style={{ color: meta?.color, background: meta?.bg }}>
                          {p}
                        </span>
                      </th>
                    );
                  })}
                  <th>Total</th>
                </tr>
              </thead>
              <tbody>
                {statuses.map(status => {
                  const rowTotal = sortedPriorities.reduce((acc, p) => acc + getCount(status, p), 0);
                  const smKey = status.replace(/\s/g, '');
                  const sm = STATUS_META[smKey];
                  return (
                    <tr key={status}>
                      <td>
                        <span className="status-label" style={{ color: sm?.color }}>
                          {status}
                        </span>
                      </td>
                      {sortedPriorities.map(p => (
                        <td key={p} className="summary-count">
                          {getCount(status, p) || <span className="zero">—</span>}
                        </td>
                      ))}
                      <td className="summary-count summary-row-total">{rowTotal}</td>
                    </tr>
                  );
                })}
                <tr className="summary-col-total">
                  <td>Total</td>
                  {sortedPriorities.map(p => (
                    <td key={p} className="summary-count">
                      {summary.filter(s => s.priority === p).reduce((a, s) => a + s.count, 0)}
                    </td>
                  ))}
                  <td className="summary-count summary-grand-total">{total}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
        <div className="modal-footer">
          <button className="btn btn-primary" onClick={onClose}>Close</button>
        </div>
      </div>
    </div>
  );
}
