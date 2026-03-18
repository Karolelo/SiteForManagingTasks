import { Routes } from '@angular/router';
import {AssignmentPage} from './features/assignment/pages/assignment-page/assignment-page';
import {UserPage} from './features/user/pages/user-page/user-page';
import {unsavedChangesGuard} from './core/guards/unsaved-changes-guard';

export const routes: Routes = [
  {
    path: 'users',
    component: UserPage
  },
  {
    path: '',
    redirectTo: '/users',
    pathMatch: 'full'
  },
  {
    path: 'assignments/:userId',
    component: AssignmentPage,
    canDeactivate: [unsavedChangesGuard]
  }
];
