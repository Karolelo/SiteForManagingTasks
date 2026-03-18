import {Component, DestroyRef, inject, signal, ViewChild} from '@angular/core';
import {BaseTaskList} from '../../components/base-task-list/base-task-list';
import {ActivatedRoute} from '@angular/router';
import {AssignTaskList} from '../../components/assign-task-list/assign-task-list';
import {TaskService} from '../../../../core/services/task.service';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';
import {MatDialog} from '@angular/material/dialog';
import {ErrorWarningDialog} from '../../../../shared/components/error-warning-dialog/error-warning-dialog';

@Component({
  selector: 'app-assignment-page',
  imports: [
    BaseTaskList,
    AssignTaskList
  ],
  templateUrl: './assignment-page.html',
  styleUrl: './assignment-page.css',
})
export class AssignmentPage {
  userId = signal<number | null>(null);
  private activatedRoute = inject(ActivatedRoute);
  private taskService = inject(TaskService);
  private destroyRef = inject(DestroyRef);
  readonly dialog = inject(MatDialog);

  //Nie wiedziałem jak to zrobić reaktywnie, nie jak w starym angularze
  //przez referencje, też tak najwygodniej
  @ViewChild(AssignTaskList) assignTaskList!: AssignTaskList;
  constructor() {
    this.activatedRoute.params
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((params) => {
        const id = parseInt(params['userId'], 10);
        this.userId.set(isNaN(id) ? null : id);
      });
  }

  protected onTaskAssigned($event: number[]) {
    const userId = this.userId();
    if (userId === null) return;

    this.taskService.assignTasksToUser(userId, $event)
      .subscribe({
        next: () => {
          this.taskService.reloadAll();
          this.assignTaskList.clearSelectedIds();
        },
        error: (error) => this.dialog.open(ErrorWarningDialog, {
          data: {
            errorType: 'Error during assigning tasks',
            errorMessage: error.error.errors
          }
        })
      });
  }
  protected readonly parseInt = parseInt;
}


