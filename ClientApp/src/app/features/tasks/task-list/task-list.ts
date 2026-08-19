import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { TaskService } from '../../../core/services/task';
import { CategoryService } from '../../../core/services/category';
import { Category } from '../../../core/models/category';
import {
  PagedResult,
  PRIORITY_BADGES,
  PRIORITY_LABELS,
  TaskPriority,
  TaskQuery,
  TodoTask
} from '../../../core/models/task';
import { apiErrorMessage } from '../../../core/api-error';

const PAGE_SIZES = [5, 10, 20, 50];

@Component({
  selector: 'app-task-list',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './task-list.html'
})
export class TaskList {
  private readonly taskService = inject(TaskService);
  private readonly categoryService = inject(CategoryService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly searchInput = new Subject<string>();

  protected readonly result = signal<PagedResult<TodoTask> | null>(null);
  protected readonly categories = signal<Category[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly saving = signal(false);
  protected readonly formError = signal<string | null>(null);
  protected readonly formOpen = signal(false);
  protected readonly editingTask = signal<TodoTask | null>(null);

  protected readonly query = signal<TaskQuery>({
    page: 1,
    pageSize: 10,
    search: null,
    categoryId: null,
    isCompleted: null
  });

  protected readonly pageSizes = PAGE_SIZES;
  protected readonly priorityLabels = PRIORITY_LABELS;
  protected readonly priorityBadges = PRIORITY_BADGES;
  protected readonly priorities = [
    TaskPriority.Low,
    TaskPriority.Medium,
    TaskPriority.High,
    TaskPriority.Critical
  ];

  protected readonly pages = computed(() => {
    const result = this.result();

    if (!result || result.totalPages === 0) {
      return [];
    }

    const first = Math.max(1, result.page - 2);
    const last = Math.min(result.totalPages, result.page + 2);
    const pages: number[] = [];

    for (let page = first; page <= last; page++) {
      pages.push(page);
    }

    return pages;
  });

  protected readonly rangeStart = computed(() => {
    const result = this.result();
    return result && result.totalCount > 0 ? (result.page - 1) * result.pageSize + 1 : 0;
  });

  protected readonly rangeEnd = computed(() => {
    const result = this.result();
    return result ? (result.page - 1) * result.pageSize + result.items.length : 0;
  });

  protected readonly form = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(2000)]],
    priority: [TaskPriority.Medium],
    dueDate: [''],
    categoryId: ['']
  });

  constructor() {
    this.searchInput
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe(value => this.patchQuery({ search: value.trim() || null, page: 1 }));

    this.loadCategories();
    this.load();
  }

  protected onSearchInput(event: Event): void {
    this.searchInput.next((event.target as HTMLInputElement).value);
  }

  protected onCategoryFilter(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.patchQuery({ categoryId: value ? Number(value) : null, page: 1 });
  }

  protected onStatusFilter(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.patchQuery({ isCompleted: value === '' ? null : value === 'true', page: 1 });
  }

  protected onPageSize(event: Event): void {
    this.patchQuery({ pageSize: Number((event.target as HTMLSelectElement).value), page: 1 });
  }

  protected goToPage(page: number): void {
    this.patchQuery({ page });
  }

  protected toggleCompleted(task: TodoTask): void {
    this.taskService.setCompleted(task.id, !task.isCompleted).subscribe({
      next: updated => this.replaceTask(updated),
      error: error => this.error.set(apiErrorMessage(error, 'Could not update the task.'))
    });
  }

  protected openCreate(): void {
    this.editingTask.set(null);
    this.formError.set(null);
    this.form.reset({
      title: '',
      description: '',
      priority: TaskPriority.Medium,
      dueDate: '',
      categoryId: ''
    });
    this.formOpen.set(true);
  }

  protected openEdit(task: TodoTask): void {
    this.editingTask.set(task);
    this.formError.set(null);
    this.form.reset({
      title: task.title,
      description: task.description ?? '',
      priority: task.priority,
      dueDate: task.dueDate ? task.dueDate.slice(0, 10) : '',
      categoryId: task.categoryId === null ? '' : String(task.categoryId)
    });
    this.formOpen.set(true);
  }

  protected closeForm(): void {
    this.formOpen.set(false);
    this.editingTask.set(null);
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const request = {
      title: value.title.trim(),
      description: value.description.trim() || null,
      priority: Number(value.priority) as TaskPriority,
      dueDate: value.dueDate ? new Date(value.dueDate).toISOString() : null,
      categoryId: value.categoryId ? Number(value.categoryId) : null
    };

    this.saving.set(true);
    this.formError.set(null);

    const editing = this.editingTask();
    const request$ = editing
      ? this.taskService.update(editing.id, request)
      : this.taskService.create(request);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.closeForm();
        this.load();
      },
      error: error => {
        this.saving.set(false);
        this.formError.set(apiErrorMessage(error, 'Could not save the task.'));
      }
    });
  }

  protected remove(task: TodoTask): void {
    if (!confirm(`Delete "${task.title}"?`)) {
      return;
    }

    this.taskService.delete(task.id).subscribe({
      next: () => this.load(),
      error: error => this.error.set(apiErrorMessage(error, 'Could not delete the task.'))
    });
  }

  private patchQuery(patch: Partial<TaskQuery>): void {
    this.query.update(current => ({ ...current, ...patch }));
    this.load();
  }

  private load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.taskService.getPaged(this.query()).subscribe({
      next: result => {
        this.result.set(result);
        this.loading.set(false);
      },
      error: error => {
        this.error.set(apiErrorMessage(error, 'Could not load tasks.'));
        this.loading.set(false);
      }
    });
  }

  private loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: categories => this.categories.set(categories),
      error: () => this.categories.set([])
    });
  }

  private replaceTask(updated: TodoTask): void {
    this.result.update(current => {
      if (!current) {
        return current;
      }

      return {
        ...current,
        items: current.items.map(task => (task.id === updated.id ? updated : task))
      };
    });
  }
}
