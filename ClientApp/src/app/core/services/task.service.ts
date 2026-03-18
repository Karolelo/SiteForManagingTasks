import {inject, Injectable, signal, untracked} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {BehaviorSubject, Observable} from 'rxjs';
import {PagedResultModel} from '../models/paged-result.model';
import {AppTask} from '../models/task.model';
import {rxResource} from '@angular/core/rxjs-interop';
import {AssignTasksResultModel} from '../models/assign-tasks-result.model';
import {environment} from '../../../environments/environmnet';

@Injectable({
  providedIn: 'root',
})
export class TaskService {
  private http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/api/Task`;

  private myTaskPage = signal(0);
  private availableTaskPage = signal(0);
  readonly userId = signal<number | null>(null);

  readonly userTaskResource = rxResource<PagedResultModel<AppTask>, { page: number; userId: number | null }>({
    params: () => ({ page: this.myTaskPage(), userId: this.userId() }),
    stream: ({ params }) => {
      if (params.userId === null) return new Observable();
      return this.http.get<PagedResultModel<AppTask>>(
        `${this.apiUrl}/user/${params.userId}`,
        { params: { pageNumber: params.page } }
      );
    }
  });

  readonly userAvailableTaskResource = rxResource<PagedResultModel<AppTask>, { page: number; userId: number | null }>({
    params: () => ({ page: this.availableTaskPage(), userId: this.userId() }),
    stream: ({ params }) => {
      if (params.userId === null) return new Observable();
      return this.http.get<PagedResultModel<AppTask>>(
        `${this.apiUrl}/user/available/${params.userId}`,
        { params: { pageNumber: params.page } }
      );
    }
  });

  nextUserTaskPage(): void {
    if (this.userTaskResource.value()?.hasNextPage) {
      this.myTaskPage.update(v => v + 1);
    }
  }

  previousUserTaskPage(): void {
    if (this.userTaskResource.value()?.hasPreviousPage) {
      this.myTaskPage.update(v => v - 1);
    }
  }

  nextAvailableTaskPage(): void {
    if (this.userAvailableTaskResource.value()?.hasNextPage) {
      this.availableTaskPage.update(v => v + 1);
    }
  }

  previousAvailableTaskPage(): void {
    if (this.userAvailableTaskResource.value()?.hasPreviousPage) {
      this.availableTaskPage.update(v => v - 1);
    }
  }

  assignTasksToUser(userId: number, taskIds: number[]): Observable<AssignTasksResultModel> {
    return this.http.post<AssignTasksResultModel>(
      `${this.apiUrl}/user/assigned/${userId}`,
      taskIds
    );
  }

  reloadAll(): void {
    this.userTaskResource.reload();
    this.userAvailableTaskResource.reload();
  }

  setUser(id: number): void {
    this.myTaskPage.set(0);
    this.availableTaskPage.set(0);
    this.userId.set(id);
  }
}
