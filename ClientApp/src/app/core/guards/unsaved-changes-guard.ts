import {
  ActivatedRouteSnapshot,
  CanDeactivateFn,
  RouterStateSnapshot
} from '@angular/router';
import {map} from 'rxjs';
import {inject} from '@angular/core';
import {MatDialog} from '@angular/material/dialog';
import {ConfirmDialog} from '../../shared/components/confirm-dialog/confirm-dialog';
import {AssignmentPage} from '../../features/assignment/pages/assignment-page/assignment-page';

export const unsavedChangesGuard: CanDeactivateFn<AssignmentPage> = (
  component: AssignmentPage,
  currentRoute: ActivatedRouteSnapshot,
  currentState: RouterStateSnapshot,
  nextState: RouterStateSnapshot
) => {
  const dialog = inject(MatDialog);

  if (component.assignTaskList.selectedIds().length > 0) {
    return dialog.open(ConfirmDialog).afterClosed().pipe(
      map(result => {
        return result === 'confirm';
      })
    );
  }

  return true;
}




