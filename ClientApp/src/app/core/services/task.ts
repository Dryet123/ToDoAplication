import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResult, TaskQuery, TaskRequest, TodoTask } from '../models/task';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/tasks`;

  getPaged(query: TaskQuery): Observable<PagedResult<TodoTask>> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize);

    if (query.search) {
      params = params.set('search', query.search);
    }

    if (query.categoryId !== null) {
      params = params.set('categoryId', query.categoryId);
    }

    if (query.isCompleted !== null) {
      params = params.set('isCompleted', query.isCompleted);
    }

    return this.http.get<PagedResult<TodoTask>>(this.baseUrl, { params });
  }

  getById(id: number): Observable<TodoTask> {
    return this.http.get<TodoTask>(`${this.baseUrl}/${id}`);
  }

  create(request: TaskRequest): Observable<TodoTask> {
    return this.http.post<TodoTask>(this.baseUrl, request);
  }

  update(id: number, request: TaskRequest): Observable<TodoTask> {
    return this.http.put<TodoTask>(`${this.baseUrl}/${id}`, request);
  }

  setCompleted(id: number, isCompleted: boolean): Observable<TodoTask> {
    return this.http.patch<TodoTask>(`${this.baseUrl}/${id}/status`, { isCompleted });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
