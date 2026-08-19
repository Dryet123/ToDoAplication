export enum TaskPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3
}

export const PRIORITY_LABELS: Record<TaskPriority, string> = {
  [TaskPriority.Low]: 'Low',
  [TaskPriority.Medium]: 'Medium',
  [TaskPriority.High]: 'High',
  [TaskPriority.Critical]: 'Critical'
};

export const PRIORITY_BADGES: Record<TaskPriority, string> = {
  [TaskPriority.Low]: 'text-bg-secondary',
  [TaskPriority.Medium]: 'text-bg-info',
  [TaskPriority.High]: 'text-bg-warning',
  [TaskPriority.Critical]: 'text-bg-danger'
};

export interface TodoTask {
  id: number;
  title: string;
  description: string | null;
  isCompleted: boolean;
  priority: TaskPriority;
  createdAt: string;
  dueDate: string | null;
  completedAt: string | null;
  categoryId: number | null;
  categoryName: string | null;
}

export interface TaskRequest {
  title: string;
  description: string | null;
  priority: TaskPriority;
  dueDate: string | null;
  categoryId: number | null;
}

export interface TaskQuery {
  page: number;
  pageSize: number;
  search: string | null;
  categoryId: number | null;
  isCompleted: boolean | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
