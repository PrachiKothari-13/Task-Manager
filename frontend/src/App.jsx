import { useState, useEffect, useCallback } from 'react';
import { api, auth } from './api/tasks';
import { PRIORITY_META, STATUS_META, STATUS_OPTIONS, PRIORITY_OPTIONS } from './types/constants';
import TaskForm from './components/TaskForm';
import SummaryPanel from './components/SummaryPanel';
import LoginPage from './components/LoginPage';
import './index.css';

export default function App() {
  const [user, setUser] = useState(() => auth.getUser());
  const [tasks, setTasks] = useState([]);
  const [summary, setSummary] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [editingTask, setEditingTask] = useState(null);
  const [showSummary, setShowSummary] = useState(false);
  const [filters, setFilters] = useState({ status: '', priority: '' });
  const [toast, setToast] = useState(null);
const handleLogin = (username) => setUser(username);

  const handleLogout = () => {
    auth.clearSession();
    setUser(null);
    setTasks([]);
  };

  const showToast = (msg, type = 'success') => {
    setToast({ msg, type });
    setTimeout(() => setToast(null), 3000);
  };

const loadTasks = useCallback(async () => {
    if (!auth.isLoggedIn()) return;
    try {
      setLoading(true);
      setError(null);
      const data = await api.getTasks(filters);
      setTasks(data);
    } catch (e) {
      setError(e.message);
    } finally {
      setLoading(false);
    }
  }, [filters]);

  useEffect(() => {
    if (user) loadTasks();
  }, [loadTasks, user]);

  const handleStatusChange = async (task, newStatusValue) => {
    try {
      await api.updateTask(task.id, {
        title: task.title,
        description: task.description,
        status: parseInt(newStatusValue),
        priority: task.priorityValue,
        assignedTo: task.assignedTo,
      });
      showToast(`"${task.title}" moved to ${STATUS_OPTIONS.find(s => s.value === parseInt(newStatusValue))?.label}`);
      loadTasks();
    } catch (e) {
      showToast(e.message, 'error');
    }
  };

  const handleDelete = async (task) => {
    if (!confirm(`Delete "${task.title}"? This action cannot be undone.`)) return;
    try {
      await api.deleteTask(task.id);
      showToast(`"${task.title}" deleted`);
      loadTasks();
    } catch (e) {
      showToast(e.message, 'error');
    }
  };

  const handleFormSuccess = (msg) => {
    showToast(msg);
    setShowForm(false);
    setEditingTask(null);
    loadTasks();
  };

  const handleEdit = (task) => {
    setEditingTask(task);
    setShowForm(true);
  };

  const loadSummary = async () => {
    const data = await api.getSummary();
    setSummary(data);
    setShowSummary(true);
  };

  const priorityOrder = { Critical: 0, High: 1, Medium: 2, Low: 3 };
  const grouped = STATUS_OPTIONS.map(s => ({
    ...s,
    tasks: tasks
      .filter(t => t.statusValue === s.value)
      .sort((a, b) => (priorityOrder[a.priority] ?? 9) - (priorityOrder[b.priority] ?? 9)),
  }));

  const activeFilters = filters.status !== '' || filters.priority !== '';

  if (!user) return <LoginPage onLogin={handleLogin} />;

  return (
    <div className="app">
      {/* Header */}
      <header className="app-header">
        <div className="header-inner">
          <div className="header-brand">
            <span className="brand-mark">TM</span>
            <div>
              <h1 className="brand-name">TaskManager</h1>
              <p className="brand-sub">Internal team tracker</p>
            </div>
          </div>
          <div className="header-actions">
            <button className="btn btn-ghost" onClick={loadSummary}>Summary</button>
            <button className="btn btn-primary" onClick={() => { setEditingTask(null); setShowForm(true); }}>
              + New Task
            </button>
            <div className="user-pill">
              <span className="user-name">{user}</span>
              <button className="btn btn-ghost btn-sm" onClick={handleLogout}>Sign out</button>
            </div>
          </div>
        </div>
      </header>

      {/* Filter bar */}
      <div className="filter-bar">
        <div className="filter-bar-inner">
          <div className="filter-group">
            <label className="filter-label">Status</label>
            <select
              className="filter-select"
              value={filters.status}
              onChange={e => setFilters(f => ({ ...f, status: e.target.value }))}
            >
              <option value="">All statuses</option>
              {STATUS_OPTIONS.map(o => (
                <option key={o.value} value={o.value}>{o.label}</option>
              ))}
            </select>
          </div>
          <div className="filter-group">
            <label className="filter-label">Priority</label>
            <select
              className="filter-select"
              value={filters.priority}
              onChange={e => setFilters(f => ({ ...f, priority: e.target.value }))}
            >
              <option value="">All priorities</option>
              {PRIORITY_OPTIONS.map(o => (
                <option key={o.value} value={o.value}>{o.label}</option>
              ))}
            </select>
          </div>
          {activeFilters && (
            <button
              className="btn btn-ghost btn-sm"
              onClick={() => setFilters({ status: '', priority: '' })}
            >
              Clear filters
            </button>
          )}
          <span className="task-count">
            {tasks.length} task{tasks.length !== 1 ? 's' : ''}
          </span>
        </div>
      </div>

      {/* Main content */}
      <main className="main-content">
        {loading && (
          <div className="state-container">
            <div className="spinner" />
            <p className="state-label">Loading tasks…</p>
          </div>
        )}

        {error && !loading && (
          <div className="state-container">
            <div className="error-card">
              <span className="error-icon">⚠</span>
              <p className="error-msg">{error}</p>
              <button className="btn btn-primary btn-sm" onClick={loadTasks}>Retry</button>
            </div>
          </div>
        )}

        {!loading && !error && tasks.length === 0 && (
          <div className="state-container">
            <div className="empty-state">
              <div className="empty-icon">☐</div>
              <h3>No tasks found</h3>
              <p>{activeFilters ? 'Try clearing your filters.' : 'Create your first task to get started.'}</p>
              {!activeFilters && (
                <button className="btn btn-primary" onClick={() => setShowForm(true)}>+ New Task</button>
              )}
            </div>
          </div>
        )}

        {!loading && !error && tasks.length > 0 && (
          <div className="board">
            {grouped.map(col => (
              <div key={col.value} className="board-col">
                <div className="col-header">
                  <span className={`col-dot status-dot-${col.label.replace(/\s/g, '')}`} />
                  <span className="col-title">{col.label}</span>
                  <span className="col-count">{col.tasks.length}</span>
                </div>
                <div className="col-cards">
                  {col.tasks.map(task => (
                    <TaskCard
                      key={task.id}
                      task={task}
                      onStatusChange={handleStatusChange}
                      onEdit={handleEdit}
                      onDelete={handleDelete}
                    />
                  ))}
                  {col.tasks.length === 0 && (
                    <div className="col-empty">No tasks here</div>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </main>

      {/* Modals */}
      {showForm && (
        <TaskForm
          task={editingTask}
          onSuccess={handleFormSuccess}
          onCancel={() => { setShowForm(false); setEditingTask(null); }}
        />
      )}

      {showSummary && (
        <SummaryPanel
          summary={summary}
          onClose={() => setShowSummary(false)}
        />
      )}

      {/* Toast */}
      {toast && (
        <div className={`toast toast-${toast.type}`}>{toast.msg}</div>
      )}
    </div>
  );
}

function TaskCard({ task, onStatusChange, onEdit, onDelete }) {
  const pm = PRIORITY_META[task.priority] || PRIORITY_META.Medium;
  const sm = STATUS_META[task.status] || {};
  const initials = task.assignedTo
    ? task.assignedTo.split(' ').map(n => n[0]).join('').slice(0, 2).toUpperCase()
    : '?';

  const date = new Date(task.modifiedDate).toLocaleDateString('en-GB', {
    day: 'numeric', month: 'short'
  });

  return (
    <div className="task-card">
      <div className="card-top">
        <span className="priority-badge" style={{ color: pm.color, background: pm.bg }}>
          <span className="priority-dot" style={{ background: pm.dot }} />
          {task.priority}
        </span>
        <div className="card-actions">
          <button className="icon-btn" onClick={() => onEdit(task)} title="Edit task">✎</button>
          <button className="icon-btn icon-btn-danger" onClick={() => onDelete(task)} title="Delete task">✕</button>
        </div>
      </div>

      <h3 className="card-title">{task.title}</h3>
      {task.description && (
        <p className="card-desc">{task.description}</p>
      )}

      <div className="card-footer">
        <div className="card-meta">
          {task.assignedTo && (
            <span className="avatar" title={task.assignedTo}>{initials}</span>
          )}
          <span className="card-date">{date}</span>
        </div>
        <select
          className="status-select"
          value={task.statusValue}
          style={{ color: sm.color, background: sm.bg }}
          onChange={e => onStatusChange(task, e.target.value)}
        >
          {STATUS_OPTIONS.map(o => (
            <option key={o.value} value={o.value}>{o.label}</option>
          ))}
        </select>
      </div>
    </div>
  );
}
