import { useState, useEffect } from 'react';
import { api } from '../api/tasks';
import { STATUS_OPTIONS, PRIORITY_OPTIONS } from '../types/constants';

const EMPTY = {
  title: '',
  description: '',
  status: 0,
  priority: 1,
  assignedTo: '',
};

export default function TaskForm({ task, onSuccess, onCancel }) {
  const isEdit = Boolean(task);
  const [form, setForm] = useState(EMPTY);
  const [errors, setErrors] = useState({});
  const [saving, setSaving] = useState(false);
  const [apiError, setApiError] = useState(null);

  useEffect(() => {
    if (task) {
      setForm({
        title: task.title || '',
        description: task.description || '',
        status: task.statusValue ?? 0,
        priority: task.priorityValue ?? 1,
        assignedTo: task.assignedTo || '',
      });
    } else {
      setForm(EMPTY);
    }
  }, [task]);

  const validate = () => {
    const e = {};
    if (!form.title.trim()) e.title = 'Title is required';
    else if (form.title.length > 200) e.title = 'Max 200 characters';
    if (form.description && form.description.length > 2000) e.description = 'Max 2000 characters';
    if (form.assignedTo && form.assignedTo.length > 100) e.assignedTo = 'Max 100 characters';
    return e;
  };

  const set = (field) => (e) => {
    setForm(f => ({ ...f, [field]: e.target.value }));
    setErrors(er => ({ ...er, [field]: undefined }));
  };

  const handleSubmit = async () => {
    const errs = validate();
    if (Object.keys(errs).length) { setErrors(errs); return; }

    setSaving(true);
    setApiError(null);
    try {
      const payload = {
        title: form.title.trim(),
        description: form.description.trim() || null,
        status: parseInt(form.status),
        priority: parseInt(form.priority),
        assignedTo: form.assignedTo.trim() || null,
      };

      if (isEdit) {
        await api.updateTask(task.id, payload);
        onSuccess(`"${payload.title}" updated`);
      } else {
        await api.createTask(payload);
        onSuccess(`"${payload.title}" created`);
      }
    } catch (e) {
      setApiError(e.message);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={e => e.target === e.currentTarget && onCancel()}>
      <div className="modal">
        <div className="modal-header">
          <h2 className="modal-title">{isEdit ? 'Edit task' : 'New task'}</h2>
          <button className="icon-btn" onClick={onCancel}>✕</button>
        </div>

        {apiError && (
          <div className="form-api-error">{apiError}</div>
        )}

        <div className="modal-body">
          <div className="form-field">
            <label className="form-label">
              Title <span className="required">*</span>
            </label>
            <input
              className={`form-input ${errors.title ? 'input-error' : ''}`}
              type="text"
              placeholder="What needs to be done?"
              value={form.title}
              onChange={set('title')}
              autoFocus
            />
            {errors.title && <span className="field-error">{errors.title}</span>}
          </div>

          <div className="form-field">
            <label className="form-label">Description</label>
            <textarea
              className={`form-textarea ${errors.description ? 'input-error' : ''}`}
              placeholder="Add more context…"
              rows={3}
              value={form.description}
              onChange={set('description')}
            />
            {errors.description && <span className="field-error">{errors.description}</span>}
          </div>

          <div className="form-row">
            <div className="form-field">
              <label className="form-label">Status</label>
              <select className="form-select" value={form.status} onChange={set('status')}>
                {STATUS_OPTIONS.map(o => (
                  <option key={o.value} value={o.value}>{o.label}</option>
                ))}
              </select>
            </div>
            <div className="form-field">
              <label className="form-label">Priority</label>
              <select className="form-select" value={form.priority} onChange={set('priority')}>
                {PRIORITY_OPTIONS.map(o => (
                  <option key={o.value} value={o.value}>{o.label}</option>
                ))}
              </select>
            </div>
          </div>

          <div className="form-field">
            <label className="form-label">Assigned to</label>
            <input
              className={`form-input ${errors.assignedTo ? 'input-error' : ''}`}
              type="text"
              placeholder="Team member name"
              value={form.assignedTo}
              onChange={set('assignedTo')}
            />
            {errors.assignedTo && <span className="field-error">{errors.assignedTo}</span>}
          </div>
        </div>

        <div className="modal-footer">
          <button className="btn btn-ghost" onClick={onCancel} disabled={saving}>Cancel</button>
          <button className="btn btn-primary" onClick={handleSubmit} disabled={saving}>
            {saving ? 'Saving…' : isEdit ? 'Save changes' : 'Create task'}
          </button>
        </div>
      </div>
    </div>
  );
}
