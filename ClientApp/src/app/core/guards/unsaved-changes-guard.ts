import {
  ActivatedRouteSnapshot,
  CanActivateFn,
  CanDeactivate,
  GuardResult,
  MaybeAsync,
  RouterStateSnapshot
} from '@angular/router';
import {AssignTaskList} from '../../features/assignment/components/assign-task-list/assign-task-list';
import {map, Observable, Subject} from 'rxjs';
import {inject, Signal, signal} from '@angular/core';
import {MatDialog} from '@angular/material/dialog';
import {ConfirmDialog} from '../../shared/components/confirm-dialog/confirm-dialog';
import {AssignmentPage} from '../../features/assignment/pages/assignment-page/assignment-page';

export class UnsavedChangesGuard implements CanDeactivate<AssignmentPage> {
  private discardSignal = signal<boolean>(false);
  readonly dialog = inject(MatDialog);
  get discard$(): Signal<boolean> {
    return this.discardSignal.asReadonly();
  }

  discard(): void {
    this.discardSignal.set(true);
  }

  keep(): void {
    this.discardSignal.set(false);
  }
  canDeactivate(component: AssignmentPage, currentRoute: ActivatedRouteSnapshot,
                currentState: RouterStateSnapshot, nextState: RouterStateSnapshot): MaybeAsync<GuardResult> {

    if (component.assignTaskList.selectedIds().length > 0) {
      return this.dialog.open(ConfirmDialog).afterClosed().pipe(
        map(result => {
          return result === 'confirm';
        })
      )
    }

    return true;
  }



}
