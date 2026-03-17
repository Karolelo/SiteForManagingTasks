import { Component } from '@angular/core';
import {UserList} from '../../components/user-list/user-list';

@Component({
  selector: 'app-user-page',
  imports: [
    UserList
  ],
  templateUrl: './user-page.html',
  styleUrl: './user-page.css',
})
export class UserPage {

}
