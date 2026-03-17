import {TaskStatus, TaskType} from './enums';

interface BaseTask {
  id: number;
  title: string;
  difficulty: 1 | 2 | 3 | 4 | 5;
  type: TaskType;
  isAssigned: boolean;
}

export interface  DeploymentTask extends BaseTask {
  $type: 'deployment';
  deadline: string;
  scope: string;
  status: TaskStatus;
}

export interface MaintenanceTask extends BaseTask {
  $type: 'maintenance';
  deadline: string;
  services: string;
  servers: string;
  status: TaskStatus;
}

export interface ImplementationTask extends BaseTask {
  $type: 'implementation';
  content: string;
  status: TaskStatus;
}

export type AppTask = DeploymentTask | ImplementationTask | MaintenanceTask;

export function asDeploymentTask(task: AppTask): DeploymentTask {
  return task as DeploymentTask;
}

export function asImplementationTask(task: AppTask): ImplementationTask {
  return task as ImplementationTask;
}

export function asMaintenanceTask(task: AppTask): MaintenanceTask {
  return task as MaintenanceTask;
}
