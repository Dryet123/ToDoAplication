import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CategoryService } from '../../../core/services/category';
import { Category } from '../../../core/models/category';
import { apiErrorMessage } from '../../../core/api-error';

@Component({
  selector: 'app-category-list',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './category-list.html'
})
export class CategoryList {
  private readonly categoryService = inject(CategoryService);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly categories = signal<Category[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly saving = signal(false);
  protected readonly formError = signal<string | null>(null);
  protected readonly formOpen = signal(false);
  protected readonly editingCategory = signal<Category | null>(null);

  protected readonly form = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.maxLength(500)]],
    color: ['#0d6efd']
  });

  constructor() {
    this.load();
  }

  protected openCreate(): void {
    this.editingCategory.set(null);
    this.formError.set(null);
    this.form.reset({ name: '', description: '', color: '#0d6efd' });
    this.formOpen.set(true);
  }

  protected openEdit(category: Category): void {
    this.editingCategory.set(category);
    this.formError.set(null);
    this.form.reset({
      name: category.name,
      description: category.description ?? '',
      color: category.color ?? '#0d6efd'
    });
    this.formOpen.set(true);
  }

  protected closeForm(): void {
    this.formOpen.set(false);
    this.editingCategory.set(null);
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const request = {
      name: value.name.trim(),
      description: value.description.trim() || null,
      color: value.color || null
    };

    this.saving.set(true);
    this.formError.set(null);

    const editing = this.editingCategory();
    const request$ = editing
      ? this.categoryService.update(editing.id, request)
      : this.categoryService.create(request);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.closeForm();
        this.load();
      },
      error: error => {
        this.saving.set(false);
        this.formError.set(apiErrorMessage(error, 'Could not save the category.'));
      }
    });
  }

  protected remove(category: Category): void {
    if (!confirm(`Delete "${category.name}"? Tasks in it stay, but lose the category.`)) {
      return;
    }

    this.categoryService.delete(category.id).subscribe({
      next: () => this.load(),
      error: error => this.error.set(apiErrorMessage(error, 'Could not delete the category.'))
    });
  }

  private load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.categoryService.getAll().subscribe({
      next: categories => {
        this.categories.set(categories);
        this.loading.set(false);
      },
      error: error => {
        this.error.set(apiErrorMessage(error, 'Could not load categories.'));
        this.loading.set(false);
      }
    });
  }
}
