import {Component, inject, signal} from '@angular/core';
import {BaseTaskList} from '../../components/base-task-list/base-task-list';
import {ActivatedRoute} from '@angular/router';
import {AssignTaskList} from '../../components/assign-task-list/assign-task-list';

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
  userId = signal('');
  private activatedRoute = inject(ActivatedRoute);

  constructor() {
    this.activatedRoute.params.subscribe((params) =>{
      this.userId.set(params['userId']);
    })
  }

  protected readonly Number = Number;
}
