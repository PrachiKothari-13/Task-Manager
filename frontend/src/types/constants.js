export const STATUS_OPTIONS = [
  { value: 0, label: 'To Do' },
  { value: 1, label: 'In Progress' },
  { value: 2, label: 'Done' },
  { value: 3, label: 'Blocked' },
];

export const PRIORITY_OPTIONS = [
  { value: 0, label: 'Low' },
  { value: 1, label: 'Medium' },
  { value: 2, label: 'High' },
  { value: 3, label: 'Critical' },
];

export const PRIORITY_META = {
  Low:      { color: '#6B7280', bg: '#F3F4F6', dot: '#9CA3AF' },
  Medium:   { color: '#1D4ED8', bg: '#DBEAFE', dot: '#3B82F6' },
  High:     { color: '#92400E', bg: '#FEF3C7', dot: '#F59E0B' },
  Critical: { color: '#991B1B', bg: '#FEE2E2', dot: '#EF4444' },
};

export const STATUS_META = {
  ToDo:       { color: '#374151', bg: '#F9FAFB', label: 'To Do' },
  InProgress: { color: '#1D4ED8', bg: '#EFF6FF', label: 'In Progress' },
  Done:       { color: '#065F46', bg: '#D1FAE5', label: 'Done' },
  Blocked:    { color: '#7C2D12', bg: '#FFF7ED', label: 'Blocked' },
};
