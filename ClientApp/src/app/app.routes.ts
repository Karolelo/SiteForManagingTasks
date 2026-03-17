import { Routes } from '@angular/router';
import {AssignmentPage} from './features/assignment/pages/assignment-page/assignment-page';
import {UserPage} from './features/user/pages/user-page/user-page';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/users',
    pathMatch: 'full'
  },
  {
    path: 'assignments/:userId',
    component: AssignmentPage
  },
  {
    path: 'users',
    component: UserPage
  }
];
