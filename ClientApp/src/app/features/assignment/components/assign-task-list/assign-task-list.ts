import {Component, computed, effect, inject, input, output, signal} from '@angular/core';
import {TaskService} from '../../../../core/services/task.service';
import {asDeploymentTask, asImplementationTask, asMaintenanceTask} from '../../../../core/models/task.model';
import {TaskType} from '../../../../core/models/enums';
import {DifficultyBadge} from '../../../../shared/components/difficulty-badge/difficulty-badge';
import {
  MatAccordion,
  MatExpansionPanel,
  MatExpansionPanelDescription,
  MatExpansionPanelHeader, MatExpansionPanelTitle
} from '@angular/material/expansion';
import {MatIcon} from '@angular/material/icon';
import {MatProgressSpinner} from '@angular/material/progress-spinner';
import {MatCheckbox} from '@angular/material/checkbox';
import {MatButton} from '@angular/material/button';
import {ListNavigator} from '../../../../shared/components/list-navigator/list-navigator';
@Component({
  selector: 'app-assign-task-list',
  imports: [
    DifficultyBadge,
    MatAccordion,
    MatExpansionPanel,
    MatExpansionPanelDescription,
    MatExpansionPanelHeader,
    MatExpansionPanelTitle,
    MatIcon,
    MatProgressSpinner,
    MatCheckbox,
    MatButton,
    ListNavigator
  ],
  templateUrl: './assign-task-list.html',
  styleUrl: './assign-task-list.css',
})
export class AssignTaskList  {
  readonly userId = input.required<number>();
  protected taskService = inject(TaskService);

  readonly pagedResults = computed(() => this.taskService.userAvailableTaskResource.value());
  readonly isLoading = computed(() => this.taskService.userAvailableTaskResource.isLoading());

  readonly taskAssigned = output<number[]>();
  selectedIds = signal<number[]>([]);

  protected readonly TaskType = TaskType;
  readonly asDeployment = asDeploymentTask;
  readonly asImplementation = asImplementationTask;
  readonly asMaintenance = asMaintenanceTask;
  constructor() {
    effect(()=>{
      this.taskService.setUser(this.userId());
    })
  }

  protected toggleTask(id: number, checked: boolean): void {
    if(checked) {
      this.selectedIds.update(ids => [...ids,id]);
    } else {
      this.selectedIds.update(ids => ids.filter(i => i !== id));
    }
  }

  previousPage(): void {
    this.taskService.previousAvailableTaskPage();
  }

  nextPage(): void {
    this.taskService.nextAvailableTaskPage();
  }

  protected assignTasks(): void{
    this.taskAssigned.emit(this.selectedIds());
  }

  clearSelectedIds(): void {
    this.selectedIds.set([]);
  }
}
