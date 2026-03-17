import { Component } from '@angular/core';
import {BaseTaskList} from '../../../assignment/components/base-task-list/base-task-list';
import {UserList} from '../../components/user-list/user-list';

@Component({
  selector: 'app-user-page',
  imports: [
    BaseTaskList,
    UserList
  ],
  templateUrl: './user-page.html',
  styleUrl: './user-page.css',
})
export class UserPage {

}
