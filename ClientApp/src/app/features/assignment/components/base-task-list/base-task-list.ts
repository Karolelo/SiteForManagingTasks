import {Component, computed, effect, inject, input, InputSignal} from '@angular/core';
import {TaskService} from '../../../../core/services/task.service';
import { asDeploymentTask, asImplementationTask, asMaintenanceTask} from '../../../../core/models/task.model';
import {PagedResultModel} from '../../../../core/models/paged-result.model';
import {
  MatAccordion,
  MatExpansionPanel,
  MatExpansionPanelDescription, MatExpansionPanelHeader,
  MatExpansionPanelTitle
} from '@angular/material/expansion';
import {MatProgressSpinner} from '@angular/material/progress-spinner';
import {TaskType} from '../../../../core/models/enums';
import {DifficultyBadge} from '../../../../shared/components/difficulty-badge/difficulty-badge';
import {MatIcon} from '@angular/material/icon';

@Component({
  selector: 'app-base-task-list',
  imports: [
    MatExpansionPanel,
    MatExpansionPanelTitle,
    MatExpansionPanelDescription,
    MatAccordion,
    MatExpansionPanelHeader,
    MatProgressSpinner,
    DifficultyBadge,
    MatIcon
  ],
  templateUrl: './base-task-list.html',
  styleUrl: './base-task-list.css',
})
export class BaseTaskList {
  readonly userId = input.required<number>();
  protected taskService = inject(TaskService);

  readonly pagedResults = computed(() => this.taskService.userTaskResource.value());
  readonly isLoading = computed(() => this.taskService.userTaskResource.isLoading());

  protected readonly TaskType = TaskType;
  readonly asDeployment = asDeploymentTask;
  readonly asImplementation = asImplementationTask;
  readonly asMaintenance = asMaintenanceTask;
  constructor() {
    effect(()=>{
      this.taskService.setUser(this.userId());
    })
  }


}
