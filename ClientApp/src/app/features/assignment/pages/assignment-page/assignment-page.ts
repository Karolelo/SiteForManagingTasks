import { Component } from '@angular/core';
import {BaseTaskList} from '../../components/base-task-list/base-task-list';

@Component({
  selector: 'app-assignment-page',
  imports: [
    BaseTaskList
  ],
  templateUrl: './assignment-page.html',
  styleUrl: './assignment-page.css',
})
export class AssignmentPage {

}
