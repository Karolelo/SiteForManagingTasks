import {Component, inject, OnInit} from '@angular/core';
import {UserModel} from '../../core/models/user.model';
import {UserService} from '../../core/services/user.service';
import {MatCard, MatCardActions, MatCardHeader, MatCardSubtitle, MatCardTitle} from '@angular/material/card';
import {MatButton} from '@angular/material/button';

@Component({
  selector: 'app-user-list',
  imports: [
    MatCardHeader,
    MatCard,
    MatCardTitle,
    MatCardSubtitle,
    MatButton,
    MatCardActions
  ],
  templateUrl: './user-list.html',
  styleUrl: './user-list.css',
})
export class UserList implements OnInit{
  private userService = inject(UserService)
  users: UserModel[] = [];


   ngOnInit(): void {
    this.userService.getAllUsers().subscribe({
     next: (users) => this.users = users,
     error: (err)=> console.log(err) //rozwiązanie tymczasowe potem zmienie to jakos
    })
   }

   goToUsersTasks(userId: number): void {

   }

}
